using ShopOrders.Core.Abstractions;
using ShopOrders.Core.Domain;

namespace ShopOrders.Core.Storage;

/// <summary>
/// Потокобезпечне сховище замовлень у пам'яті на базі словника.
/// </summary>
public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly Dictionary<int, Order> _orders = new();

    /// <inheritdoc />
    public void Add(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        if (!_orders.TryAdd(order.Id, order))
        {
            throw new InvalidOperationException($"Замовлення з Id={order.Id} вже існує");
        }
    }

    /// <inheritdoc />
    public Order? GetById(int id)
    {
        _orders.TryGetValue(id, out var order);
        return order;
    }

    /// <inheritdoc />
    public IReadOnlyList<Order> GetAll() => _orders.Values.ToList();
}
