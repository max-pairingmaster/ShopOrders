# Архітектура рішення ShopOrders

## 1. Огляд архітектури та шари застосунку

Архітектура проєкту `ShopOrders` побудована на принципах багатошарової чистої архітектури (Clean / Onion Architecture) та принципах SOLID. Правило залежностей строго регламентує напрямок зв'язків: зовнішні шари залежать від внутрішніх, а шар бізнес-домену є повністю ізольованим і не залежить від деталей реалізації, сховищ чи користувацького інтерфейсу.

| Шар | Відповідальність (1 речення) | Ключові класи та інтерфейси | Заборони (що категорично заборонено) |
| :--- | :--- | :--- | :--- |
| **Domain** | Визначає чисті сутності предметної області, інваріанти бізнес-правил та розрахунки вартості зі знижками. | `Order`, `OrderLine`, `Customer`, `OrderStatus`, `PricingRules` | Заборонено залежності від зовнішніх NuGet-пакетів (крім BCL), введення/виведення (I/O), логування, прямий доступ до файлів чи мережі. |
| **Core / Application** | Оркеструє виконання прикладних сценаріїв використання (UC-01..UC-05), визначає інтерфейси сервісів та сховищ. | `OrderService`, `IPricingPolicy`, `IOrderRepository`, `INotifier`, `Result<T>` | Заборонено консольне введення/виведення (`Console.ReadLine`/`WriteLine`), прямий запуск UI, реалізацію збереження на диск безпосередньо в логіці. |
| **Infrastructure** | Реалізує інтерфейси збереження стану, файловий аудит операцій та взаємодію із зовнішніми джерелами даних. | `InMemoryOrderRepository`, `FileAuditLog`, `JsonOrderRepository` | Заборонено містити бізнес-правила розрахунків і модифікувати інваріанти замовлення поза контрактами домену. |
| **Presentation (App)** | Забезпечує консольний інтерфейс користувача, барикаду валідації вхідних даних та конфігурацію залежностей застосунку. | `Program` (Composition Root), `OrderLineParser`, логери консолі | Заборонено виконувати бізнес-розрахунки вартості та реалізовувати бізнес-правила безпосередньо в контролерах/консолі. |

---

## 2. Схема залежностей між компонентами

### Mermaid-діаграма

```mermaid
graph TD
    subgraph Presentation ["Presentation Layer (ShopOrders.App)"]
        CR["Program.cs (Composition Root)"]
        Parser["OrderLineParser (Валідаційна барикада)"]
    end

    subgraph Core ["Application / Core Layer (ShopOrders.Core)"]
        OS["OrderService (Use Cases UC-01..UC-05)"]
        RepoInt["<<interface>> IOrderRepository"]
        PricingInt["<<interface>> IPricingPolicy"]
        NotifierInt["<<interface>> INotifier"]
    end

    subgraph Domain ["Domain Layer (ShopOrders.Domain)"]
        Order["Order (Aggregate Root)"]
        Line["OrderLine"]
        Cust["Customer"]
        Status["OrderStatus (Enum)"]
        PRules["PricingRules (Заокруглення AwayFromZero)"]
    end

    subgraph Infrastructure ["Infrastructure Layer (ShopOrders.Core.Storage)"]
        MemRepo["InMemoryOrderRepository"]
        Audit["FileAuditLog"]
        Policies["DiscountPricingPolicy / Regular / Vip"]
    end

    CR --> Parser
    CR --> OS
    CR --> MemRepo
    CR --> Policies
    CR --> Audit

    OS --> RepoInt
    OS --> PricingInt
    OS --> NotifierInt
    OS --> Order

    MemRepo -.->|implements| RepoInt
    Policies -.->|implements| PricingInt
    Audit -.->|implements| NotifierInt

    Order *-- Line
    Order o-- Cust
    Order --> Status
    Order --> PRules
```

### Графічна схема архітектури
Діаграма архітектурних зв'язків збережена у файлі `docs/chart_architecture.png` (Рисунок 1 у звіті).

---

## 3. Закріплення правила залежностей

Правило залежностей закріплене на рівні посилань проєктів (`.csproj`):
1. `ShopOrders.Domain` не посилається на жоден інший проєкт рішення.
2. `ShopOrders.Core` посилається виключно на `ShopOrders.Domain` та абстракції BCL.
3. `ShopOrders.App` посилається на `ShopOrders.Core` та `ShopOrders.Domain`, виступаючи композиційним коренем.
4. У тестовому проєкті `ShopOrders.Tests` реалізовано набір модульних перевірок, що підтверджують незмінність інваріантів та ізольованість обчислень.

---

## 4. Композиційний корінь (Composition Root)

Створення та зв'язування життєвих циклів усіх залежностей зосереджено в одній точці — точці входу `src/ShopOrders.App/Program.cs`:

```csharp
// Налаштування фабрики логування з 3 рівнями (Debug, Information, Warning/Critical)
using var factory = LoggerFactory.Create(builder =>
{
    builder.AddSimpleConsole(options =>
    {
        options.TimestampFormat = "HH:mm:ss ";
        options.IncludeScopes = true;
    });
    builder.SetMinimumLevel(LogLevel.Debug);
});

var logger = factory.CreateLogger<OrderService>();
var appLogger = factory.CreateLogger("Program");

// Збирання графа об'єктів (Composition Root)
using var audit = new FileAuditLog("audit.log");
IOrderRepository repository = new InMemoryOrderRepository();
IPricingPolicy pricing = new DiscountPricingPolicy(0.05m); // Знижка 5% за сумою
var service = new OrderService(repository, pricing, logger);
```

---

## 5. Точки розширення системи (Extension Points)

Архітектура надає щонайменше три чіткі точки розширення за принципом відкритості/закритості (Open/Closed Principle):

1. **Стратегія ціноутворення (`IPricingPolicy`):**
   - Дозволяє додавати нові типи знижок (наприклад, сезонні знижки, промокоди, багаторівневі накопичувальні сітки) без модифікації коду `OrderService` чи сутності `Order`.
   - Наявні реалізації: `RegularPricingPolicy`, `DiscountPricingPolicy`, `VipPricingPolicy`.

2. **Сховище замовлень (`IOrderRepository`):**
   - Дозволяє замінити збереження в пам'яті (`InMemoryOrderRepository`) на збереження у JSON-файлах (`JsonFileOrderRepository`), реляційній базі даних (через EF Core/Dapper) або хмарному сховищі без зміни прикладних сервісів.

3. **Підсистема аудиту та сповіщень (`INotifier` / `IAuditLog`):**
   - Забезпечує інтеграцію з різними каналами фіксації подій (файловий журнал `FileAuditLog`, відправка email-повідомлень, push-сповіщень або інтеграція з брокерами повідомлень типу RabbitMQ/Kafka).
