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

    private static string? Validate(OrderRequest req)
    {
        if (req.Items is null) return "ERR: null";
        if (req.Items.Count == 0) return "ERR: empty";
        if (req.State is not (DocState.New or DocState.Paid))
            return "ERR: state";
        if (!req.Client.HasValidEmail) return "ERR: mail";
        return null;
    }

    private static decimal Subtotal(IReadOnlyList<LineItem> items)
    {
        decimal sum = 0m;
        foreach (var it in items) sum += it.Qty * it.Price;
        return sum;
    }

    public string Handle(OrderRequest req)
    {
        var error = Validate(req);
        if (error != null) return error;

        _log.Add("ok " + req.DocId);

        _tmpSum = Subtotal(req.Items!);
        _tmpDiscount = _discounts.For(_tmpSum, req.Client);
        decimal ship = _shipping.For(_tmpSum - _tmpDiscount);
        decimal total = _tmpSum - _tmpDiscount + ship;

        if (req.SendMail)
        {
            _log.Add("mail -> " + req.Client.Email);
        }

        return _report.Build(req, _tmpDiscount, ship, total);
    }

    public decimal Preview(Customer client, IReadOnlyList<LineItem> items)
    {
        var subtotal = Subtotal(items);
        var discount = _discounts.For(subtotal, client);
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
