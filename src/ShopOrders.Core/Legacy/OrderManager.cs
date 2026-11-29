#pragma warning disable CA1822 // Legacy code demonstration
namespace ShopOrders.Core.Legacy;

/// <summary>
/// Клас-Бог (God-Object) з порушенням усіх п'яти принципів SOLID.
/// </summary>
public class OrderManager
{
    // Порушення DIP: жорстке створення залежностей через new у полях
    private readonly FileOrderStore _store = new();
    private readonly SmtpMailer _mailer = new();

    /// <summary>
    /// Порушення SRP (розрахунок + зміна стану + збереження у файл + email).
    /// Порушення OCP (ланцюг if/else за типом клієнта).
    /// </summary>
    /// <returns></returns>
    public decimal Place(LegacyOrder order, string customerType)
    {
        ArgumentNullException.ThrowIfNull(order);

        decimal total = 0m;
        foreach (var line in order.Lines)
        {
            total += line.UnitPrice * line.Quantity;
        }

        // Порушення OCP:
        if (customerType == "regular")
        {
            total *= 0.95m;
        }
        else if (customerType == "vip")
        {
            total *= 0.90m;
        }
        else if (customerType == "staff")
        {
            total *= 0.70m;
        }

        if (total > 1000m)
        {
            total -= 50m;
        }

        order.Total = total;
        order.Status = 1;

        // Порушення SRP та DIP:
        _store.SaveToFile(order, "orders.json");
        _mailer.Send(order.Email, "Order " + order.Id, total.ToString(System.Globalization.CultureInfo.InvariantCulture));

        return total;
    }

    /// <summary>
    /// Порушення SRP: змішування бізнес-логіки та форматування з операціями введення-виведення.
    /// </summary>
    /// <returns></returns>
    public string BuildCsvReport(List<LegacyOrder> orders)
    {
        ArgumentNullException.ThrowIfNull(orders);

        var text = "id;total;status" + Environment.NewLine;
        foreach (var o in orders)
        {
            text += o.Id + ";" + o.Total + ";" + o.Status + Environment.NewLine;
        }

        // Побічний ефект
        File.WriteAllText("report.csv", text);
        return text;
    }

    /// <summary>
    /// Порушення LSP: підстановка нащадка, який ламає контракт батька.
    /// </summary>
    public void Archive(LegacyOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);

        LegacyOrder archived = new LegacyArchivedOrder(order.Id);
        foreach (var line in order.Lines)
        {
            // Виклик призведе до NotSupportedException під час виконання!
            archived.AddLine(line);
        }

        _store.SaveToFile(archived, "archive.json");
    }
}
