using ShopOrders.Core.Abstractions;
using ShopOrders.Core.Domain;

namespace ShopOrders.Core.Pricing;

/// <summary>
/// Політика спеціальних цін для VIP-клієнтів (10% знижки).
/// </summary>
public sealed class VipPricingPolicy : IPricingPolicy
{
    /// <inheritdoc />
    public decimal PriceOf(OrderLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return Math.Round(line.Amount * 0.90m, 2);
    }
}
