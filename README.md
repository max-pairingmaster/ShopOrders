# ShopOrders — Індивідуальний проєкт (Варіант № 1)

[![CI](https://github.com/max-pairingmaster/ShopOrders/actions/workflows/ci.yml/badge.svg)](https://github.com/max-pairingmaster/ShopOrders/actions/workflows/ci.yml)

Навчальний підсумковий проєкт із дисципліни «Конструювання програмного забезпечення».  
**Студент:** Бузницький Максим, 4 курс, група 472.  
**Тема:** Індивідуальний проєкт: конструювання застосунку за варіантом (СР № 3).  
**Варіант № 1:** Облік замовлень інтернет-магазину. Сценарії: UC-01 «Оформити замовлення», UC-02 «Оплатити замовлення», UC-03 «Скасувати замовлення», UC-04 «Переглянути стан», UC-05 «Звіт: Продажі за період». Розрахункове правило: розрахунок знижки за сумою й статусом покупця (`decimal`, заокруглення `MidpointRounding.AwayFromZero` до 2 знаків).

---

## 1. Швидкий старт (Запуск із 3 команд)

```bash
git clone https://github.com/max-pairingmaster/ShopOrders.git
cd ShopOrders
dotnet run --project src/ShopOrders.App -c Release
```

---

## 2. Структура та архітектура рішення
Проєкт побудовано за принципами Clean Architecture та SOLID:
- `ShopOrders.Domain` — чисті сутності предметної області (`Order`, `OrderLine`, `Customer`, `OrderStatus`) та інваріанти бізнес-правил без зовнішніх залежностей.
- `ShopOrders.Core` — ядро прикладних сценаріїв (сервіс `OrderService`, абстракції `IPricingPolicy`, `IOrderRepository`, `INotifier`, стратегії знижок `DiscountPricingPolicy`, `VipPricingPolicy`).
- `ShopOrders.App` — консольний інтерфейс, точка входу (Composition Root у `Program.cs`), барикада валідації `OrderLineParser`, конфігурація логування 3 рівнів.
- `ShopOrders.Tests` — 52 модульних тести xUnit для домену та сервісів.
- `ShopOrders.Legacy.Tests` — 12 регресійних тестів легасі-модуля (разом 64 тести).

Детальний опис наведено у [docs/architecture.md](docs/architecture.md).

---

## 3. Модульні тести та покриття коду
- **Кількість тестів:** 64 модульні тести (усі зелені).
- **Рядкове покриття бізнес-логіки (Line Coverage):** 72.1 % (`ShopOrders.Core`), 92.5 % (`ShopOrders.Domain`).
- **Покриття гілок (Branch Coverage):** 69.4 % (`ShopOrders.Core`), 100.0 % (`ShopOrders.Domain`).
- **Тестові дублери:** розроблено фіктивне сховище `FakeOrderRepository` та заглушку стратегії цін `StubPricingPolicy`.

Локальний запуск тестів зі збиранням покриття:
```bash
dotnet test --collect:"XPlat Code Coverage"
```

---

## 4. Конвеєр безперервної інтеграції (CI)
Конвеєр GitHub Actions (`.github/workflows/ci.yml`) містить 7 послідовних кроків:
1. Отримання сирцевого коду (`actions/checkout@v4`).
2. Встановлення .NET 8 SDK (`actions/setup-dotnet@v4`).
3. Відновлення NuGet-залежностей (`dotnet restore`).
4. Перевірка форматування коду (`dotnet format --verify-no-changes --no-restore`).
5. Суворе складання Release з аналізаторами (`dotnet build -c Release -warnaserror --no-restore`).
6. Виконання тестів із перевіркою покриття (`dotnet test -c Release --no-restore /p:Threshold=45`).
7. Збереження артефакту звіту покриття (`actions/upload-artifact@v4`).

**Локальна команда-еквівалент конвеєра:**
```bash
dotnet restore && dotnet format --verify-no-changes --no-restore && dotnet build -c Release -warnaserror --no-restore && dotnet test -c Release --no-restore
```

---

## 5. Безпека та надійність
- **Валідаційна барикада:** сирий ввід перевіряється методом `OrderLineParser.Parse`, що повертає функціональний результат `Result<T>`.
- **Безпека секретів:** секретні параметри та ключі ізольовані в `SecurityConfig`, не зберігаються у відкритому вигляді в репозиторії.
- **Аудит залежностей:** увімкнено `NuGetAudit` та `NuGetAuditMode=all` для автоматичного виявлення вразливостей пакетів.

---

## 6. Інженерна документація
- [docs/spec.md](docs/spec.md) — Повна специфікація вимог, словник домену та сценарії UC-01..UC-05.
- [docs/architecture.md](docs/architecture.md) — Опис шарів, заборон, діаграма залежностей та точки розширення.
- [docs/user-guide.md](docs/user-guide.md) — Посібник користувача з 4 наскрізними прикладами та інструкцією бекапу.
- [docs/decisions.md](docs/decisions.md) — Журнал архітектурних рішень (6 ADR, включно зі свідомою відмовою).
- [docs/self-check.md](docs/self-check.md) — Чекліст самооцінки на 20 пунктів, 3 підсумкові показники та PERT-оцінка.

---

## 7. Дані застосунку
- `data/products.json` — первинний довідник товарів і цін.
- `data/orders.json` — збережені замовлення та демонстраційні записи.
- `audit.log` — локальний журнал аудиту бізнес-операцій.

---

## 8. Автор
Студент: Бузницький Максим, група 472.  
GitHub: [@max-pairingmaster](https://github.com/max-pairingmaster)
