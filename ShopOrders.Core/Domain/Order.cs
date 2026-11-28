namespace ShopOrders.Core.Domain;

/// <summary>Замовлення покупця.</summary>
public sealed class Order
{
    private readonly List<OrderLine> _lines = new();

    public int Id { get; init; }

    public int CustomerId { get; init; }

    public OrderStatus Status { get; set; } = OrderStatus.New;

    public DateTimeOffset CreatedAt { get; init; }

    public IReadOnlyList<OrderLine> Lines => _lines;

    /// <summary>Додає рядок до замовлення.</summary>
    /// <param name="line">Позиція товару для додавання.</param>
    public void AddLine(OrderLine line) => _lines.Add(line);

    /// <summary>Обчислює суму замовлення.</summary>
    /// <returns>Підсумкова вартість усіх позицій замовлення.</returns>
    public decimal Total()
    {
        decimal sum = 0m;
        foreach (OrderLine line in _lines)
        {
            sum += line.Amount;
        }

        return sum;
    }
}
