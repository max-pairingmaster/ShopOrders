using ShopOrders.Core.Domain;

namespace ShopOrders.Core.Abstractions;

/// <summary>
/// Інтерфейс стратегії ціноутворення для окремої позиції (OCP).
/// </summary>
public interface IPricingPolicy
{
    /// <summary>
    /// Розраховує підсумкову вартість товарної позиції за правилами політики.
    /// </summary>
    /// <returns></returns>
    decimal PriceOf(OrderLine line);
}
