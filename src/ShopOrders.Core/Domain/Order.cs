namespace ShopOrders.Core.Domain;

/// <summary>
/// Агрегат замовлення з інкапсульованою колекцією та контролем станів.
/// </summary>
public sealed class Order
{
    private readonly List<OrderLine> _lines = new();

    /// <summary>
    /// Ініціалізує нове замовлення у початковому стані New.
    /// </summary>
    public Order(int id, int customerId, DateOnly createdAt)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(customerId);

        Id = id;
        CustomerId = customerId;
        CreatedAt = createdAt;
        Status = OrderStatus.New;
    }

    /// <summary>
    /// Gets унікальний ідентифікатор замовлення.
    /// </summary>
    public int Id { get; }

    /// <summary>
    /// Gets ідентифікатор покупця.
    /// </summary>
    public int CustomerId { get; }

    /// <summary>
    /// Gets дата створення замовлення.
    /// </summary>
    public DateOnly CreatedAt { get; }

    /// <summary>
    /// Gets поточний статус замовлення в життєвому циклі.
    /// </summary>
    public OrderStatus Status { get; private set; }

    /// <summary>
    /// Gets список позицій замовлення тільки для читання.
    /// </summary>
    public IReadOnlyList<OrderLine> Lines => _lines;

    /// <summary>
    /// Додає позицію до замовлення.
    /// </summary>
    public void AddLine(OrderLine line)
    {
        ArgumentNullException.ThrowIfNull(line);

        if (Status != OrderStatus.New)
        {
            throw new InvalidOperationException("Позиції додають лише до нового документа");
        }

        _lines.Add(line);
    }

    /// <summary>
    /// Переводить замовлення в стан Paid після оплати.
    /// </summary>
    public void Pay()
    {
        if (Status != OrderStatus.New)
        {
            throw new InvalidOperationException("Перехід заборонено");
        }

        if (_lines.Count == 0)
        {
            throw new InvalidOperationException("Документ порожній");
        }

        Status = OrderStatus.Paid;
    }

    /// <summary>
    /// Переводить замовлення в стан Shipped.
    /// </summary>
    public void Ship()
    {
        if (Status != OrderStatus.Paid)
        {
            throw new InvalidOperationException("Відправити можна лише оплачене замовлення");
        }

        Status = OrderStatus.Shipped;
    }

    /// <summary>
    /// Скасовує неоплачене замовлення.
    /// </summary>
    public void Cancel()
    {
        if (Status != OrderStatus.New)
        {
            throw new InvalidOperationException("Скасувати можна лише неоплачене замовлення");
        }

        Status = OrderStatus.Cancelled;
    }

    /// <summary>
    /// Оформлює повернення товару протягом гарантованих 14 днів.
    /// </summary>
    public void Return(DateOnly returnDate)
    {
        if (Status != OrderStatus.Shipped)
        {
            throw new InvalidOperationException("Повернути можна лише відправлене замовлення");
        }

        if (returnDate.DayNumber - CreatedAt.DayNumber > 14)
        {
            throw new InvalidOperationException("Термін повернення (14 днів) вичерпано");
        }

        Status = OrderStatus.Returned;
    }
}
