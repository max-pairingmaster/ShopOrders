using ShopOrders.Core.Abstractions;
using ShopOrders.Core.Domain;

namespace ShopOrders.Core.Services;

/// <summary>
/// Прикладний сервіс обробки та розрахунку замовлень (дотримання SRP, DIP).
/// </summary>
public sealed class OrderService
{
    private readonly IOrderRepository _repository;
    private readonly IPricingPolicy _pricing;

    /// <summary>
    /// Впровадження залежностей через конструктор (без new).
    /// </summary>
    public OrderService(IOrderRepository repository, IPricingPolicy pricing)
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(pricing);

        _repository = repository;
        _pricing = pricing;
    }

    /// <summary>
    /// Розміщує замовлення у сховищі.
    /// </summary>
    public void Place(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        _repository.Add(order);
    }

    /// <summary>
    /// Обчислює підсумкову вартість замовлення за встановленою політикою.
    /// </summary>
    public decimal TotalOf(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        decimal total = 0m;
        foreach (var line in order.Lines)
        {
            total += _pricing.PriceOf(line);
        }

        return total;
    }
}
