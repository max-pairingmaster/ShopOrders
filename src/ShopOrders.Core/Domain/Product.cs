namespace ShopOrders.Core.Domain;

/// <summary>
/// Товар на складі (облікова сутність зі змінним залишком).
/// </summary>
public sealed class Product
{
    private int _stock;
    private decimal _price;

    /// <summary>
    /// Ініціалізує товар та перевіряє інваріанти.
    /// </summary>
    public Product(int id, string sku, string name, decimal price, int initialStock)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(sku);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(price, 0m);
        ArgumentOutOfRangeException.ThrowIfNegative(initialStock);

        Id = id;
        Sku = sku;
        Name = name;
        _price = price;
        _stock = initialStock;
    }

    /// <summary>
    /// Gets ідентифікатор товару.
    /// </summary>
    public int Id { get; }

    /// <summary>
    /// Gets артикул товару.
    /// </summary>
    public string Sku { get; }

    /// <summary>
    /// Gets назва товару.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets поточна ціна товару.
    /// </summary>
    public decimal Price => _price;

    /// <summary>
    /// Gets кількість на складі.
    /// </summary>
    public int Stock => _stock;

    /// <summary>
    /// Зменшує залишок на складі.
    /// </summary>
    public void Reserve(int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        if (quantity > _stock)
        {
            throw new InvalidOperationException("Недостатньо товару на складі");
        }

        _stock -= quantity;
    }
}
