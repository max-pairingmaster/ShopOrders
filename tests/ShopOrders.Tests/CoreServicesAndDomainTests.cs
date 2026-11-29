using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging.Abstractions;
using ShopOrders.Core;
using ShopOrders.Core.Abstractions;
using ShopOrders.Core.Domain;
using ShopOrders.Core.Errors;
using ShopOrders.Core.Pricing;
using ShopOrders.Core.Reporting;
using ShopOrders.Core.Services;
using ShopOrders.Core.Storage;
using Xunit;

namespace ShopOrders.Tests;

public class CoreServicesAndDomainTests
{
    [Fact]
    public void OrderService_PlaceAndLoad_Success()
    {
        var repo = new InMemoryOrderRepository();
        var pricing = new RegularPricingPolicy();
        var service = new OrderService(repo, pricing, NullLogger<OrderService>.Instance);

        var order = new Order(101, 1, new DateOnly(2026, 11, 29));
        service.Place(order);

        var loaded = service.Load(101);
        Assert.NotNull(loaded);
        Assert.Equal(101, loaded.Id);
    }

    [Fact]
    public void OrderService_AddLine_ValidNewOrder_AddsSuccessfully()
    {
        var repo = new InMemoryOrderRepository();
        var pricing = new RegularPricingPolicy();
        var service = new OrderService(repo, pricing);

        var order = new Order(102, 1, new DateOnly(2026, 11, 29));
        service.Place(order);

        service.AddLine(102, new OrderLine("SKU-TEST", 2, 150m));

        var loaded = service.Load(102);
        Assert.NotNull(loaded);
        Assert.Single(loaded.Lines);
        Assert.Equal(300m, service.TotalOf(loaded));
    }

    [Fact]
    public void OrderService_AddLine_NonExistingOrder_ThrowsDomainRuleException()
    {
        var repo = new InMemoryOrderRepository();
        var service = new OrderService(repo, new RegularPricingPolicy());

        var ex = Assert.Throws<DomainRuleException>(() => service.AddLine(999, new OrderLine("SKU", 1, 100m)));
        Assert.Equal("order.exists", ex.Rule);
    }

    [Fact]
    public void OrderService_Pay_Success_ChangesStatusToPaid()
    {
        var repo = new InMemoryOrderRepository();
        var pricing = new RegularPricingPolicy();
        var service = new OrderService(repo, pricing);

        var order = new Order(103, 1, new DateOnly(2026, 11, 29));
        service.Place(order);
        service.AddLine(103, new OrderLine("SKU-1", 1, 200m));

        service.Pay(103, 200m);

        var loaded = service.Load(103);
        Assert.NotNull(loaded);
        Assert.Equal(OrderStatus.Paid, loaded.Status);
    }

    [Fact]
    public void OrderService_Pay_InsufficientAmount_ThrowsDomainRuleException()
    {
        var repo = new InMemoryOrderRepository();
        var service = new OrderService(repo, new RegularPricingPolicy());

        var order = new Order(104, 1, new DateOnly(2026, 11, 29));
        service.Place(order);
        service.AddLine(104, new OrderLine("SKU-1", 1, 500m));

        var ex = Assert.Throws<DomainRuleException>(() => service.Pay(104, 400m));
        Assert.Equal("order.amount", ex.Rule);
    }

    [Fact]
    public void OrderService_Cancel_Success_ChangesStatusToCancelled()
    {
        var repo = new InMemoryOrderRepository();
        var service = new OrderService(repo, new RegularPricingPolicy());

        var order = new Order(105, 1, new DateOnly(2026, 11, 29));
        service.Place(order);

        service.Cancel(105, "Клієнт передумав");

        var loaded = service.Load(105);
        Assert.NotNull(loaded);
        Assert.Equal(OrderStatus.Cancelled, loaded.Status);
    }

    [Fact]
    public void PricingPolicies_Regular_Vip_Discount_CalculateCorrectly()
    {
        var line = new OrderLine("SKU-A", 2, 1000m); // 2000m

        var regular = new RegularPricingPolicy();
        Assert.Equal(2000m, regular.PriceOf(line));

        var vip = new VipPricingPolicy();
        Assert.Equal(1800m, vip.PriceOf(line)); // 10% discount

        var discount = new DiscountPricingPolicy(0.15m);
        Assert.Equal(1700m, discount.PriceOf(line)); // 15% discount
    }

    [Fact]
    public void DiscountPricingPolicy_InvalidRate_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new DiscountPricingPolicy(-0.1m));
        Assert.Throws<ArgumentOutOfRangeException>(() => new DiscountPricingPolicy(0.6m));
    }

    private static readonly string[] _sampleRows = ["Рядок 1", "Рядок 2"];

    [Fact]
    public void ReportBuilder_BuildsFormattedText()
    {
        var builder = new ReportBuilder { Title = "Продажі" };
        var result = builder.Build(_sampleRows);

        Assert.Contains("ПРОДАЖІ", result);
        Assert.Contains("Рядок 1", result);
        Assert.Contains("Рядок 2", result);
    }

    [Fact]
    public void OrderCsvReport_BuildCsv_ProducesValidHeaderAndRows()
    {
        var order1 = new Order(1, 10, new DateOnly(2026, 11, 20));
        var order2 = new Order(2, 20, new DateOnly(2026, 11, 21));

        var csv = OrderCsvReport.BuildCsv(new[] { order1, order2 });

        Assert.Contains("id;status;items_count", csv);
        Assert.Contains("1;New;0", csv);
        Assert.Contains("2;New;0", csv);
    }

    [Fact]
    public void Customer_Validation_WorksCorrectly()
    {
        var customer = new Customer(1, "Тарас Шевченко", "taras@example.com") { IsRegular = true };
        Assert.Equal("Тарас Шевченко", customer.FullName);
        Assert.Equal("taras@example.com", customer.Email);
        Assert.True(customer.IsRegular);

        Assert.Throws<ArgumentException>(() => new Customer(2, "Іван", "invalid-email"));
    }

    [Fact]
    public void Product_Reserve_ReducesStockOrThrows()
    {
        var product = new Product(1, "SKU-P", "Товар", 100m, 5);
        Assert.Equal(5, product.Stock);

        product.Reserve(3);
        Assert.Equal(2, product.Stock);

        Assert.Throws<InvalidOperationException>(() => product.Reserve(10));
    }

    [Fact]
    public void InMemoryOrderRepository_DuplicateId_ThrowsInvalidOperationException()
    {
        var repo = new InMemoryOrderRepository();
        var order = new Order(501, 1, new DateOnly(2026, 11, 29));
        repo.Add(order);

        Assert.Throws<InvalidOperationException>(() => repo.Add(order));
        Assert.Single(repo.GetAll());
    }

    [Fact]
    public void OrderService_Pay_Overpayment_LogsWarningAndPays()
    {
        var repo = new InMemoryOrderRepository();
        var service = new OrderService(repo, new RegularPricingPolicy());

        var order = new Order(106, 1, new DateOnly(2026, 11, 29));
        service.Place(order);
        service.AddLine(106, new OrderLine("SKU-1", 1, 100m));

        service.Pay(106, 150m); // overpayment

        var loaded = service.Load(106);
        Assert.NotNull(loaded);
        Assert.Equal(OrderStatus.Paid, loaded.Status);
    }

    [Fact]
    public void OrderService_AddLine_NotNewOrder_ThrowsDomainRuleException()
    {
        var repo = new InMemoryOrderRepository();
        var service = new OrderService(repo, new RegularPricingPolicy());

        var order = new Order(107, 1, new DateOnly(2026, 11, 29));
        service.Place(order);
        service.Cancel(107, "Скасовано");

        var ex = Assert.Throws<DomainRuleException>(() => service.AddLine(107, new OrderLine("SKU-1", 1, 100m)));
        Assert.Equal("order.editable", ex.Rule);
    }

    [Fact]
    public void VersionInfo_Current_ReturnsValidVersion()
    {
        var v = VersionInfo.Current();
        Assert.False(string.IsNullOrWhiteSpace(v));
    }

    private static readonly string[] _testRows = ["10", "abc", "-5", "0", "25"];

    [Fact]
    public void CountValidQuantities_FiltersCorrectly()
    {
        var count = OrderService.CountValidQuantities(_testRows);
        Assert.Equal(2, count);
    }
}
