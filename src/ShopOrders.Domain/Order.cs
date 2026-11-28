namespace ShopOrders.Domain;

/// <summary>
/// Представляє замовлення інтернет-магазину.
/// </summary>
public class Order
{
    /// <summary>
    /// Ставка податку на додану вартість (20%).
    /// </summary>
    private const decimal VatRate = 0.2m;

    /// <summary>
    /// Поріг суми для знижки постійному покупцю.
    /// </summary>
    private const decimal RegularDiscountThreshold = 1000m;

    /// <summary>
    /// Частка знижки постійному покупцю (10%).
    /// </summary>
    private const decimal RegularDiscountRate = 0.10m;

    /// <summary>
    /// Поріг суми для знижки на велике замовлення.
    /// </summary>
    private const decimal LargeOrderThreshold = 5000m;

    /// <summary>
    /// Частка знижки на велике замовлення (15%).
    /// </summary>
    private const decimal LargeOrderDiscountRate = 0.15m;

    /// <summary>
    /// Кількість рядків, з якої діє гуртова знижка.
    /// </summary>
    private const int BulkLineCount = 10;

    /// <summary>
    /// Сума гуртової знижки, грн.
    /// </summary>
    private const decimal BulkDiscountAmount = 100m;

    /// <summary>
    /// Максимально допустима кількість
    /// рядків у замовленні.
    /// </summary>
    private const int MaxLineCount = 100;

    /// <summary>
    /// Мінімальна допустима довжина імені покупця.
    /// </summary>
    private const int MinCustomerNameLength = 2;

    /// <summary>
    /// Стан: новий.
    /// </summary>
    private const int StatusNew = 0;

    /// <summary>
    /// Стан: оплачений.
    /// </summary>
    private const int StatusPaid = 1;

    /// <summary>
    /// Стан: відправлений.
    /// </summary>
    private const int StatusShipped = 2;

    /// <summary>
    /// Стан: скасований.
    /// </summary>
    private const int StatusCancelled = 3;

    private readonly List<string[]> _lines = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="Order"/> class.
    /// Ініціалізує новий екземпляр класу <see cref="Order"/>.
    /// </summary>
    /// <param name="id">Ідентифікатор замовлення.</param>
    /// <param name="customerName">Ім'я або прізвище покупця.</param>
    public Order(string id, string customerName)
    {
        Id = id;
        CustomerName = customerName;
        CreatedAt = DateTime.Now;
    }

    /// <summary>
    /// Gets отримує унікальний ідентифікатор замовлення.
    /// </summary>
    public string Id { get; private set; }

    /// <summary>
    /// Gets отримує ім'я або прізвище покупця.
    /// </summary>
    public string CustomerName { get; private set; }

    /// <summary>
    /// Поточний статус замовлення
    /// у життєвому циклі.
    /// </summary>
    public int Status { get; private set; }

    /// <summary>
    /// Gets отримує дату та час створення замовлення.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Додає до замовлення рядок із товаром.
    /// </summary>
    /// <param name="sku">Артикул товару.</param>
    /// <param name="quantity">Кількість одиниць.</param>
    /// <param name="unitPrice">Ціна за одиницю, грн.</param>
    public void AddLine(string sku, int quantity, decimal unitPrice)
    {
        string[] line = new string[3];
        line[0] = sku;
        line[1] = quantity.ToString();
        line[2] = unitPrice.ToString();
        _lines.Add(line);
    }

    /// <summary>
    /// Обчислює підсумкову суму замовлення
    /// з урахуванням знижок та ПДВ.
    /// </summary>
    /// <param name="isRegularCustomer">Ознака постійного покупця.</param>
    /// <returns>
    /// Підсумкова вартість замовлення.
    /// </returns>
    public decimal CalculateTotal(bool isRegularCustomer)
    {
        decimal total = 0;
        int lineCount = 0;
        for (int i = 0; i < _lines.Count; i++)
        {
            int quantity = int.Parse(_lines[i][1]);
            decimal unitPrice = decimal.Parse(_lines[i][2]);
            total = total + (quantity * unitPrice);
            lineCount = lineCount + 1;
        }

        // Порядок знижок:
        // спочатку постійному клієнту або за велику суму
        if (isRegularCustomer && total > RegularDiscountThreshold)
        {
            total *= 1m - RegularDiscountRate;
        }
        else if (total > LargeOrderThreshold)
        {
            total *= 1m - LargeOrderDiscountRate;
        }

        if (lineCount > BulkLineCount)
        {
            total -= BulkDiscountAmount;
        }

        if (total < 0)
        {
            total = 0;
        }

        // ПДВ нараховується на суму вже після всіх знижок
        total += total * VatRate;
        return Math.Round(total, 2);
    }

    /// <summary>
    /// Змінює стан замовлення,
    /// якщо перехід дозволений.
    /// </summary>
    /// <param name="newStatus">Цільовий стан замовлення.</param>
    /// <returns>
    /// true, якщо перехід виконано;
    /// false, якщо заборонено.
    /// </returns>
    public bool TryChangeStatus(int newStatus)
    {
        if (Status == StatusNew && newStatus == StatusPaid)
        {
            Status = StatusPaid;
            return true;
        }

        if (Status == StatusPaid && newStatus == StatusShipped)
        {
            Status = StatusShipped;
            return true;
        }

        if (Status == StatusNew && newStatus == StatusCancelled)
        {
            Status = StatusCancelled;
            return true;
        }

        return false;
    }

    /// <summary>
    /// Перевіряє коректність
    /// заповнення даних замовлення.
    /// </summary>
    /// <returns>true, якщо замовлення валідне; інакше false.</returns>
    public bool IsValid()
    {
        if (Id != null && Id.Length > 0
            && CustomerName != null
            && CustomerName.Length > MinCustomerNameLength
            && _lines.Count > 0
            && _lines.Count < MaxLineCount
            && Status >= StatusNew
            && Status <= StatusCancelled)
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// Формує текстовий звіт за позиціями замовлення.
    /// </summary>
    /// <returns>
    /// Текстовий звіт замовлення.
    /// </returns>
    public string BuildReport()
    {
        string s = string.Empty;
        for (int i = 0; i < _lines.Count; i++)
        {
            s = s + "Товар: " + _lines[i][0] + "; кількість: " + _lines[i][1]
                + "; ціна: " + _lines[i][2] + "; сума: "
                + (int.Parse(_lines[i][1]) * decimal.Parse(_lines[i][2])) + "\n";
        }

        s = s + "Разом: " + CalculateTotal(false) + "\n";
        return s;
    }

    /// <summary>
    /// Здійснює пошук замовлення
    /// за ідентифікатором у списку.
    /// </summary>
    /// <param name="orders">Колекція замовлень для пошуку.</param>
    /// <param name="orderId">
    /// Номер або артикул замовлення.
    /// </param>
    /// <returns>
    /// Знайдений екземпляр або null.
    /// </returns>
    public static Order? FindById(List<Order> orders, string orderId)
    {
        for (int i = 0; i < orders.Count; i++)
        {
            if (orders[i].Id == orderId)
            {
                return orders[i];
            }
        }

        return null;
    }
}
