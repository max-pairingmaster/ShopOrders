using System.Collections.Generic;
using ShopOrders.Domain;

namespace ShopOrders.Tests;

internal sealed class FakeOrderRepository : IOrderRepository
{
    private readonly Dictionary<int, Order> _items = new();

    public int SaveCalls { get; private set; }

    public void Add(Order order) => _items[order.Id] = order;

    public Order? GetById(int id) =>
        _items.TryGetValue(id, out Order? found) ? found : null;

    public void Save() => SaveCalls++;
}

internal sealed class StubPricingPolicy : IPricingPolicy
{
    private readonly decimal _price;

    public StubPricingPolicy(decimal price) => _price = price;

    public decimal PriceOf(OrderLine line) => _price;
}
