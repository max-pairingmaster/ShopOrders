namespace ShopOrders.Core.Domain;

/// <summary>
/// Архівний документ (композиція замість успадкування, дотримання LSP).
/// </summary>
public sealed class ArchivedOrder
{
    private readonly Order _order;

    /// <summary>
    /// Ініціалізує архівну копію навколо існуючого замовлення.
    /// </summary>
    public ArchivedOrder(Order order, DateOnly archivedAt)
    {
        ArgumentNullException.ThrowIfNull(order);

        _order = order;
        ArchivedAt = archivedAt;
    }

    /// <summary>
    /// Дата архівації документа.
    /// </summary>
    public DateOnly ArchivedAt { get; }

    /// <summary>
    /// Ідентифікатор замовлення.
    /// </summary>
    public int Id => _order.Id;

    /// <summary>
    /// Статус замовлення.
    /// </summary>
    public OrderStatus Status => _order.Status;

    /// <summary>
    /// Список позицій архівного замовлення тільки для читання.
    /// </summary>
    public IReadOnlyList<OrderLine> Lines => _order.Lines;
}
