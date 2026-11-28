using ShopOrders.Core.Abstractions;
using ShopOrders.Core.Domain;

namespace ShopOrders.Core.Pricing;

/// <summary>
/// Політика ціноутворення з фіксованим відсотком знижки.
/// </summary>
public sealed class DiscountPricingPolicy : IPricingPolicy
{
    private readonly decimal _rate;

    /// <summary>
    /// Ініціалізує політику з відсотком знижки (від 0.0 до 0.5).
    /// </summary>
    public DiscountPricingPolicy(decimal rate)
    {
        if (rate < 0m || rate > 0.5m)
        {
            throw new ArgumentOutOfRangeException(nameof(rate), "Знижка має бути від 0% до 50%");
        }

        _rate = rate;
    }

    /// <inheritdoc />
    public decimal PriceOf(OrderLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return Math.Round(line.Amount * (1m - _rate), 2);
    }
}
