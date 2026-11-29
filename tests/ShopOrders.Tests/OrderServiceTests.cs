using System;
using System.Collections.Generic;
using ShopOrders.Domain;
using Xunit;

namespace ShopOrders.Tests;

public class OrderServiceTests
{
    [Fact]
    public void TotalOf_TwoLines_SumsPricesFromPolicy()
    {
        var repository = new FakeOrderRepository();
        var order = new Order(7, 1);
        order.Lines.Add(new OrderLine("A-1", 2, 10m));
        order.Lines.Add(new OrderLine("B-2", 1, 30m));
        repository.Add(order);

        var service = new OrderService(
            repository, new StubPricingPolicy(25m));

        decimal actual = service.TotalOf(7);

        Assert.Equal(50m, actual);
    }

    [Fact]
    public void Place_OrderWithLines_StoresAndSavesOnce()
    {
        var repository = new FakeOrderRepository();
        var service = new OrderService(
            repository, new StubPricingPolicy(1m));
        var order = new Order(1, 5);
        order.Lines.Add(new OrderLine("A-1", 1, 5m));

        service.Place(order);

        Assert.NotNull(repository.GetById(1));
        Assert.Equal(1, repository.SaveCalls);
    }

    [Fact]
    public void TotalOf_UnknownId_ThrowsKeyNotFound()
    {
        var repository = new FakeOrderRepository();
        var service = new OrderService(
            repository, new StubPricingPolicy(10m));

        var ex = Assert.Throws<KeyNotFoundException>(
            () => service.TotalOf(999));

        Assert.Contains("999", ex.Message);
    }

    [Fact]
    public void Place_OrderWithoutLines_ThrowsInvalidOperation()
    {
        var service = new OrderService(
            new FakeOrderRepository(),
            new StubPricingPolicy(1m));
        var order = new Order(2, 5);

        Assert.Throws<InvalidOperationException>(
            () => service.Place(order));
    }
}

public class OrderLineParserValidationTests
{
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("SKU-1;2")]
    [InlineData("SKU-1;0;10.50")]
    [InlineData("SKU-1;-2;10.50")]
    [InlineData("SKU-1;2;-10.50")]
    public void TryParse_InvalidInput_ReturnsFalse(string raw)
    {
        var ok = ShopOrders.Core.OrderLineParser.TryParse(raw, out var line);
        Assert.False(ok);
        Assert.Null(line);
    }
}
