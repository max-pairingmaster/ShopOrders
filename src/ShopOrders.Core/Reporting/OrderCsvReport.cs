using System.Text;
using ShopOrders.Core.Domain;

namespace ShopOrders.Core.Reporting;

/// <summary>
/// Форматувальник звіту у формат CSV без побічних ефектів вводу-виводу (SRP).
/// </summary>
public static class OrderCsvReport
{
    /// <summary>
    /// Формує CSV-рядок за списком замовлень.
    /// </summary>
    /// <returns></returns>
    public static string BuildCsv(IEnumerable<Order> orders)
    {
        ArgumentNullException.ThrowIfNull(orders);

        var sb = new StringBuilder();
        sb.AppendLine("id;status;items_count");

        foreach (var order in orders)
        {
            sb.AppendLine($"{order.Id};{order.Status};{order.Lines.Count}");
        }

        return sb.ToString();
    }
}
