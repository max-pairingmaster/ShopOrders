using System.IO;
using ShopOrders.App.Parsing;
using ShopOrders.Core.Domain;
using ShopOrders.Core.Errors;
using ShopOrders.Core.Pricing;
using ShopOrders.Core.Services;
using ShopOrders.Core.Storage;
using Xunit;

namespace ShopOrders.Tests;

/// <summary>
/// Тести обробки помилок, барикади та керування ресурсами (ЛР 5).
/// </summary>
public class ErrorHandlingTests
{
    [Fact]
    public void OrderLineParser_WithWordQuantity_ReturnsFailure()
    {
        var result = OrderLineParser.Parse("SKU-1", "дві", "250");

        Assert.False(result.IsSuccess);
        Assert.Contains("Кількість", result.Error);
    }

    [Fact]
    public void OrderLineParser_WithNegativePrice_ReturnsFailure()
    {
        var result = OrderLineParser.Parse("SKU-1", "2", "-10");

        Assert.False(result.IsSuccess);
        Assert.Contains("Ціна не може бути від’ємною", result.Error);
    }

    [Fact]
    public void OrderService_PayWithoutOrder_ThrowsDomainRuleException()
    {
        var repo = new InMemoryOrderRepository();
        var service = new OrderService(repo, new RegularPricingPolicy());

        var ex = Assert.Throws<DomainRuleException>(() => service.Pay(999, 100m));
        Assert.Equal("order.exists", ex.Rule);
    }

    [Fact]
    public void FileAuditLog_AfterDispose_ThrowsObjectDisposedException()
    {
        var audit = new FileAuditLog("test_audit.log");
        audit.Dispose();

        Assert.Throws<ObjectDisposedException>(() => audit.Write("Test", 1));

        if (File.Exists("test_audit.log"))
        {
            File.Delete("test_audit.log");
        }
    }
}
