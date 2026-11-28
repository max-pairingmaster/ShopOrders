using System;
using System.Collections.Generic;
using System.Globalization;
using ShopOrders.Legacy;
using Xunit;

namespace ShopOrders.Legacy.Tests;

public class LegacyCharacterizationTests
{
    public LegacyCharacterizationTests()
    {
        // формат чисел залежить від культури середовища, тому фіксуємо її явно
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
    }

    private static List<LineItem> TwoLines() => new()
    {
        new LineItem { Code = "A-1", Qty = 2, Price = 150m },
        new LineItem { Code = "B-2", Qty = 1, Price = 400m }
    };

    [Theory]
    [InlineData(null, DocState.New, "a@b.c", "ERR: null")]
    [InlineData("empty", DocState.New, "a@b.c", "ERR: empty")]
    [InlineData("two", DocState.Draft, "a@b.c", "ERR: state")]
    [InlineData("two", DocState.New, "no-mail", "ERR: mail")]
    public void Handle_BadInput_ReturnsErrorCode(
        string? kindOfItems, DocState state, string mail, string expected)
    {
        var items = kindOfItems switch
        {
            "two" => TwoLines(),
            "empty" => new List<LineItem>(),
            _ => null
        };
        var sut = new LegacyProcessor();
        var client = new Customer
        {
            Id = 7,
            Name = "Іван",
            Email = mail,
            Kind = ClientKind.Regular,
            DoneCount = 0
        };
        var req = new OrderRequest(1001, client, items, state, "UAH", false);

        var actual = sut.Handle(req);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Handle_VipOrder_ReturnsExactReport()
    {
        var sut = new LegacyProcessor();
        var client = new Customer
        {
            Id = 7,
            Name = "Іван",
            Email = "a@b.c",
            Kind = ClientKind.Vip,
            DoneCount = 3
        };
        var req = new OrderRequest(1001, client, TwoLines(), DocState.New, "UAH", false);

        var report = sut.Handle(req);

        var expected =
            "Документ #1001\n" +
            "Клієнт: Іван\n" +
            "A-1 x2 = 300.00 UAH\n" +
            "B-2 x1 = 400.00 UAH\n" +
            "Знижка: 105.00 UAH\n" +
            "Доставка: 60.00 UAH\n" +
            "Разом: 655.00 UAH\n";

        Assert.Equal(expected, report);
    }

    [Theory]
    [InlineData(ClientKind.Regular, 0, 760)]
    [InlineData(ClientKind.Vip, 0, 655)]
    [InlineData(ClientKind.Staff, 0, 550)]
    [InlineData(ClientKind.Regular, 11, 725)]
    public void Preview_ByKind_ReturnsTotal(ClientKind kind, int done, decimal expected)
    {
        var sut = new LegacyProcessor();
        var client = new Customer { Kind = kind, DoneCount = done };

        var total = sut.Preview(client, TwoLines());

        Assert.Equal(expected, total);
    }

    [Fact]
    public void DescribeClient_Vip_BuildsCaption()
    {
        var c = new Customer
        {
            Name = "  іван  ",
            Email = "IVAN@MAIL.COM",
            Kind = ClientKind.Vip,
            DoneCount = 12,
            SinceUtc = new DateTime(2020, 1, 1)
        };

        var years = DateTime.Now.Year - 2020;
        var expected = "ІВАН [VIP] [ЛОЯЛЬНИЙ] <ivan@mail.com> стаж " + years;

        var actual = new LegacyProcessor().DescribeClient(c);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Preview_FreeShippingBoundary_At1000_ShippingIsZero()
    {
        var sut = new LegacyProcessor();
        var client = new Customer { Kind = ClientKind.Regular, DoneCount = 0 };
        var items = new List<LineItem>
        {
            new LineItem { Code = "ITEM-1000", Qty = 1, Price = 1000m }
        };

        var total = sut.Preview(client, items);

        Assert.Equal(1000m, total);
    }

    [Fact]
    public void Preview_FreeShippingBoundary_Below1000_ShippingCharged()
    {
        var sut = new LegacyProcessor();
        var client = new Customer { Kind = ClientKind.Regular, DoneCount = 0 };
        var items = new List<LineItem>
        {
            new LineItem { Code = "ITEM-999", Qty = 1, Price = 999m }
        };

        var total = sut.Preview(client, items);

        // 999 + 60 = 1059m
        Assert.Equal(1059m, total);
    }
}
