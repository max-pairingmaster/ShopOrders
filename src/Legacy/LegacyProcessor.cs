using System;
using System.Collections.Generic;

namespace ShopOrders.Legacy;

public class LegacyProcessor
{
    private decimal _tmpSum;
    private decimal _tmpDiscount;
    private readonly DiscountPolicy _discounts = new();
    private readonly ShippingPolicy _shipping = new();
    private readonly ReportBuilder _report = new();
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
        _tmpDiscount = _discounts.For(_tmpSum, clientKind, clientDone);
        decimal ship = _shipping.For(_tmpSum - _tmpDiscount);
        decimal total = _tmpSum - _tmpDiscount + ship;

        if (sendMail)
        {
            _log.Add("mail -> " + clientMail);
        }

        return _report.Build(docId, clientName, items!, currency, _tmpDiscount, ship, total);
    }

    public decimal Preview(ClientKind clientKind, int clientDone,
        List<LineItem> items)
    {
        var subtotal = Subtotal(items);
        var discount = _discounts.For(subtotal, clientKind, clientDone);
        var payable = subtotal - discount;
        return payable + _shipping.For(payable);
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
