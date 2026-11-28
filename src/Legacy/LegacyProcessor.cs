using System;
using System.Collections.Generic;

namespace ShopOrders.Legacy;

public sealed class Customer
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public string Email { get; init; } = "";
    public ClientKind Kind { get; init; }
    public int DoneCount { get; init; }
    public DateTime SinceUtc { get; init; }

    public bool HasValidEmail =>
        Email is not null && Email.Contains("@");

    public bool IsLoyal =>
        DoneCount > PricingRules.LoyalOrders;
}

public class LineItem
{
    public string Code = "";
    public int Qty;
    public decimal Price;
    public string Group = "";
}

public class LegacyProcessor
{
    private decimal _tmpSum;
    private decimal _tmpDiscount;
    private readonly List<string> _log = new();

    private static string? Validate(List<LineItem>? items, DocState state, string? clientMail)
    {
        if (items is null) return "ERR: null";
        if (items.Count == 0) return "ERR: empty";
        if (state is not (DocState.New or DocState.Paid)) return "ERR: state";
        if (clientMail is null || !clientMail.Contains('@')) return "ERR: mail";
        return null;
    }

    internal static decimal Subtotal(IReadOnlyList<LineItem> items)
    {
        decimal sum = 0m;
        foreach (var it in items) sum += it.Qty * it.Price;
        return sum;
    }

    internal static decimal DiscountOf(decimal subtotal, ClientKind clientKind, int clientDone)
    {
        decimal rate = clientKind switch
        {
            ClientKind.Vip => PricingRules.VipRate,
            ClientKind.Staff => PricingRules.StaffRate,
            _ when clientDone > PricingRules.LoyalOrders => PricingRules.LoyalRate,
            _ => 0m
        };
        var discount = subtotal * rate;
        return discount > PricingRules.MaxDiscount ? PricingRules.MaxDiscount : discount;
    }

    internal static decimal ShippingOf(decimal payable) =>
        payable < PricingRules.FreeShipFrom ? PricingRules.ShipCost : 0m;

    public string Handle(int docId, int clientId,
        string clientName, string? clientMail,
        ClientKind clientKind, int clientDone,
        List<LineItem>? items, DocState state,
        string currency, DateTime createdAt, bool sendMail)
    {
        var error = Validate(items, state, clientMail);
        if (error != null) return error;

        _log.Add("ok " + docId);

        _tmpSum = Subtotal(items!);
        _tmpDiscount = DiscountOf(_tmpSum, clientKind, clientDone);
        decimal ship = ShippingOf(_tmpSum - _tmpDiscount);
        decimal total = _tmpSum - _tmpDiscount + ship;

        string txt = "Документ #" + docId + "\n";
        txt += "Клієнт: " + clientName + "\n";
        for (int i = 0; i < items!.Count; i++)
        {
            txt += items[i].Code + " x" + items[i].Qty + " = " +
                (items[i].Qty * items[i].Price)
                    .ToString("0.00") + " " + currency + "\n";
        }
        txt += "Знижка: " + _tmpDiscount.ToString("0.00") +
            " " + currency + "\n";
        txt += "Доставка: " + ship.ToString("0.00") +
            " " + currency + "\n";
        txt += "Разом: " + total.ToString("0.00") +
            " " + currency + "\n";

        if (sendMail)
        {
            _log.Add("mail -> " + clientMail);
        }
        return txt;
    }

    public decimal Preview(ClientKind clientKind, int clientDone,
        List<LineItem> items)
    {
        var subtotal = Subtotal(items);
        var discount = DiscountOf(subtotal, clientKind, clientDone);
        var payable = subtotal - discount;
        return payable + ShippingOf(payable);
    }

    public string DescribeClient(Customer c)
    {
        string s = c.Name.Trim().ToUpper();
        if (c.Kind == ClientKind.Vip) s += " [VIP]";
        if (c.IsLoyal) s += " [ЛОЯЛЬНИЙ]";
        s += " <" + c.Email.ToLower() + ">";
        int years = DateTime.Now.Year - c.SinceUtc.Year;
        s += " стаж " + years;
        return s;
    }

    public string DumpLog()
    {
        string r = "";
        foreach (var l in _log) r += l + "\n";
        return r;
    }
}
