using System;

namespace ShopOrders.Domain;

/// <summary>
/// Політика розрахунку знижок для замовлень.
/// </summary>
public sealed class DiscountPolicy
{
    /// <summary>
    /// Ставка знижки постійному клієнтові.
    /// </summary>
    public const decimal RegularRate = 0.05m;

    /// <summary>
    /// Додаткова ставка знижки за велике замовлення.
    /// </summary>
    public const decimal BigOrderRate = 0.10m;

    /// <summary>
    /// Межа великого замовлення, грн.
    /// </summary>
    public const decimal BigOrderFrom = 1000m;

    /// <summary>
    /// Максимальна сума знижки, грн.
    /// </summary>
    public const decimal MaxDiscount = 150m;

    /// <summary>
    /// Розраховує знижку на замовлення за сумою та статусом клієнта.
    /// </summary>
    /// <param name="amount">Сума замовлення.</param>
    /// <param name="isRegular">Чи є клієнт постійним.</param>
    /// <returns>Розмір знижки у гривнях.</returns>
    public decimal DiscountFor(decimal amount, bool isRegular)
    {
        if (amount < 0m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(amount), "Сума не може бути від’ємною.");
        }

        decimal rate = 0m;
        if (isRegular)
        {
            rate += RegularRate;
        }

        if (amount >= BigOrderFrom)
        {
            rate += BigOrderRate;
        }

        decimal discount = decimal.Round(amount * rate, 2);
        if (discount > MaxDiscount)
        {
            discount = MaxDiscount;
        }

        return discount;
    }
}
