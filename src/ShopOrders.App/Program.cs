using System.Globalization;
using Microsoft.Extensions.Logging;
using ShopOrders.App.Parsing;
using ShopOrders.Core;
using ShopOrders.Core.Abstractions;
using ShopOrders.Core.Domain;
using ShopOrders.Core.Errors;
using ShopOrders.Core.Pricing;
using ShopOrders.Core.Services;
using ShopOrders.Core.Storage;

Console.WriteLine($"ShopOrders v{VersionInfo.Current()}");

CultureInfo.CurrentCulture = new CultureInfo("uk-UA");

using var factory = LoggerFactory.Create(builder =>
{
    builder.AddSimpleConsole(options =>
    {
        options.TimestampFormat = "HH:mm:ss ";
        options.IncludeScopes = true;
    });
    builder.SetMinimumLevel(LogLevel.Debug);
});

var logger = factory.CreateLogger<OrderService>();
var appLogger = factory.CreateLogger("Program");

try
{
    using var audit = new FileAuditLog("audit.log");

    var repository = new InMemoryOrderRepository();
    IPricingPolicy pricing = new DiscountPricingPolicy(0.05m);
    var service = new OrderService(repository, pricing, logger);

    var order = new Order(1042, 100, DateOnly.FromDateTime(DateTime.Today));
    service.Place(order);
    audit.Write("Created", order.Id);

    string[][] userInputs =
    [
        new[] { "SKU-1", "дві", "250" },
        new[] { "SKU-1", "2", "250" }
    ];

    foreach (var input in userInputs)
    {
        var parsed = ShopOrders.App.Parsing.OrderLineParser.Parse(input[0], input[1], input[2]);
        if (!parsed.IsSuccess)
        {
            Console.WriteLine($"Помилка вводу: {parsed.Error}");
            continue;
        }

        service.AddLine(order.Id, parsed.Value!);
        audit.Write("AddLine", order.Id);
    }

    service.Pay(order.Id, 475.00m);
    audit.Write("Paid", order.Id);

    Console.WriteLine($"Сума: {service.TotalOf(order):0.00}");
    return 0;
}
catch (DomainRuleException ex)
{
    appLogger.LogWarning("Правило {Rule}: {Message}", ex.Rule, ex.Message);
    return 1;
}
catch (Exception ex)
{
    appLogger.LogCritical(ex, "Непередбачений збій застосунку");
    return 2;
}
