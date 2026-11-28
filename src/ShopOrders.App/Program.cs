using ShopOrders.Core.Documents;
using ShopOrders.Core.Reporting;

namespace ShopOrders.App;

internal static class Program
{
    private static void Main()
    {
        TotalRequest request = BuildRequestFromInput();
        TotalResult result = DocumentTotalCalculator.Calculate(request);
        string report = DocumentReport.TextOf(request, result);
        new DocumentReportPrinter(Console.Out).Print(report);
    }

    private static TotalRequest BuildRequestFromInput()
    {
        return new TotalRequest(
            DocumentId: 1,
            Client: new ClientInfo("Іваненко", "i@ex.com", true),
            Lines: new List<OrderLine>
            {
                new() { Sku = "A1", Quantity = 12, UnitPrice = 100m },
                new() { Sku = "B2", Quantity = 1, UnitPrice = 250m }
            },
            CreatedAt: new DateOnly(2026, 3, 10),
            CouponCode: null,
            Status: DocumentStatus.New,
            DeliveryPrice: 60m);
    }
}
