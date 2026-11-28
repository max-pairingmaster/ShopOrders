namespace ShopOrders.Core.Domain;

/// <summary>
/// Незмінна позиція замовлення із захистом інваріантів.
/// </summary>
public sealed record OrderLine
{
    /// <summary>
    /// Ініціалізує позицію замовлення та перевіряє інваріанти.
    /// </summary>
    public OrderLine(string sku, int quantity, decimal unitPrice)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sku);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        ArgumentOutOfRangeException.ThrowIfLessThan(unitPrice, 0m);

        Sku = sku;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    /// <summary>
    /// Артикул товару.
    /// </summary>
    public string Sku { get; }

    /// <summary>
    /// Кількість одиниць товару.
    /// </summary>
    public int Quantity { get; }

    /// <summary>
    /// Ціна за одиницю товару.
    /// </summary>
    public decimal UnitPrice { get; }

    /// <summary>
    /// Розрахована вартість позиції.
    /// </summary>
    public decimal Amount => UnitPrice * Quantity;
}
