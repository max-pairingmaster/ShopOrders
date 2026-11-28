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
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id));
        }

        if (string.IsNullOrWhiteSpace(sku))
        {
            throw new ArgumentException("Артикул не може бути порожнім", nameof(sku));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Назва не може бути порожньою", nameof(name));
        }

        if (price <= 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(price));
        }

        if (initialStock < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(initialStock));
        }

        Id = id;
        Sku = sku;
        Name = name;
        _price = price;
        _stock = initialStock;
    }

    /// <summary>
    /// Ідентифікатор товару.
    /// </summary>
    public int Id { get; }

    /// <summary>
    /// Артикул товару.
    /// </summary>
    public string Sku { get; }

    /// <summary>
    /// Назва товару.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Поточна ціна товару.
    /// </summary>
    public decimal Price => _price;

    /// <summary>
    /// Кількість на складі.
    /// </summary>
    public int Stock => _stock;

    /// <summary>
    /// Зменшує залишок на складі.
    /// </summary>
    public void Reserve(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity));
        }

        if (quantity > _stock)
        {
            throw new InvalidOperationException("Недостатньо товару на складі");
        }

        _stock -= quantity;
    }
}
