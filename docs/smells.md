# Реєстр дефектів проєктування успадкованого коду (Code Smells)

У ході статичного аналізу коду класу `ShopOrders.Legacy.LegacyProcessor` (лістинги 6.1–6.7) виявлено дефекти проєктування з каталогу Мартіна Фаулера. Дефекти впорядковані за пріоритетом усунення — від найбезпечніших локальних змін до глибокої архітектурної декомпозиції.

## Таблиця виявлених дефектів

| № | Дефект (Code Smell) | Місце в коді | Прояв у коді | Запланований рефакторинг | Пріоритет |
|---|---|---|---|---|---|
| 1 | **Магічні числа** (Magic Numbers) | `Handle` (р. 76, 81, 84, 87, 91), `Preview` (р. 127, 132, 137, 141) | 7 числових літералів (`0.15m`, `0.30m`, `0.05m`, `500m`, `1000m`, `60m`, `10`), що повторюються двічі | **Replace Magic Number with Constant** (`PricingRules`) | 1 (Найвищий) |
| 2 | **Одержимість примітивами** (Primitive Obsession) | `Customer` (р. 11), `Handle` (р. 32, 33), `Preview` (р. 116) | Використання `string` для статусу замовлення (`"new"`, `"paid"`) та категорії клієнта (`"vip"`, `"staff"`, `"regular"`) | **Replace Primitive with Enum** (`ClientKind`, `DocState`) | 2 |
| 3 | **Вкладені умови** (Nested Conditionals) | `Handle` (р. 36–65) | 4 рівні вкладеності `if-else`; зсув коду праворуч на 20+ пробілів («стрілоподібний код» / Arrow Anti-Pattern) | **Decompose Conditional** + **Replace Nested Conditional with Guard Clauses** | 3 |
| 4 | **Довгий метод** (Long Method) | `Handle` (р. 30–114) | 85 рядків коду; поєднує валідацію, обчислення суми, знижки, доставки, збирання текстового звіту та логування | **Extract Method** (`Subtotal`, `DiscountOf`, `ShippingOf`) | 4 |
| 5 | **Дублювання коду** (Duplicate Code) | `Handle` (р. 67–92), `Preview` (р. 119–142) | 24 рядки ідентичної бізнес-логіки розрахунку вартості замовлення, знижок за категоріями та вартості доставки | **Extract Method** + виклик спільних методів розрахунку | 5 |
| 6 | **Великий клас / Розпорошення відповідальностей** (Large Class / Divergent Change) | `LegacyProcessor` (р. 24–162) | 139 рядків коду, 6 різних відповідальностей (перевірка вхідних даних, політика знижок, доставка, генерація звіту, логування, форматування клієнта) | **Extract Class** (`DiscountPolicy`, `ShippingPolicy`, `ReportBuilder`) | 6 |
| 7 | **Довгий список параметрів** (Long Parameter List) | `Handle` (р. 30–34) | 11 вхідних параметрів; 6 параметрів стосуються виключно клієнта (`clientId`, `clientName`, `clientMail`, `clientKind`, `clientDone`, `createdAt`) | **Introduce Parameter Object** (`OrderRequest`) | 7 |
| 8 | **Заздрість до чужих даних** (Feature Envy) | `DescribeClient` (р. 145–154) | Метод не використовує жодного поля класу `LegacyProcessor`, а звертається виключно до 5 полів об'єкта `Customer` | **Move Method** (перенесення методу до класу `Customer`) | 8 |
| 9 | **Тимчасове поле** (Temporary Field) | `LegacyProcessor` (р. 26–27) | Поля `_tmpSum` та `_tmpDiscount` мають сенс лише під час виконання методу `Handle`, але зберігаються на рівні екземпляра класу | **Remove Temporary Field** (заміна на локальні змінні) | 9 |
