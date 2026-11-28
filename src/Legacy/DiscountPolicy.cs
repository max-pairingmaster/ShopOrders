using System;

namespace ShopOrders.Legacy;

public sealed class DiscountPolicy
{
    public decimal For(decimal subtotal, Customer c)
    {
        var rate = RateFor(c);
        return Math.Min(subtotal * rate, PricingRules.MaxDiscount);
    }

    public decimal For(decimal subtotal, ClientKind kind, int doneCount)
    {
        var rate = RateFor(kind, doneCount);
        return Math.Min(subtotal * rate, PricingRules.MaxDiscount);
    }

    private static decimal RateFor(Customer c) => c.Kind switch
    {
        ClientKind.Vip => PricingRules.VipRate,
        ClientKind.Staff => PricingRules.StaffRate,
        _ => c.IsLoyal ? PricingRules.LoyalRate : 0m
    };

    private static decimal RateFor(ClientKind kind, int doneCount) => kind switch
    {
        ClientKind.Vip => PricingRules.VipRate,
        ClientKind.Staff => PricingRules.StaffRate,
        _ => doneCount > PricingRules.LoyalOrders ? PricingRules.LoyalRate : 0m
    };
}
