using System.Globalization;
using ShopOrders.Core.Domain;
using ShopOrders.Core.Errors;

namespace ShopOrders.App.Parsing;

/// <summary>
/// Розбирач вхідних рядків консолі для побудови OrderLine (барикада).
/// </summary>
public static class OrderLineParser
{
    /// <summary>
    /// Безпечно перетворює сирі рядки на об'єкт OrderLine або повертає помилку.
    /// </summary>
    /// <returns></returns>
    public static Result<OrderLine> Parse(string sku, string qty, string price)
    {
        if (string.IsNullOrWhiteSpace(sku))
        {
            return Result<OrderLine>.Fail("Артикул порожній");
        }

        if (!int.TryParse(qty, out var q) || q <= 0)
        {
            return Result<OrderLine>.Fail("Кількість — ціле число більше 0");
        }

        if (!decimal.TryParse(price, CultureInfo.InvariantCulture, out var p) &&
            !decimal.TryParse(price, new CultureInfo("uk-UA"), out p))
        {
            return Result<OrderLine>.Fail("Ціна вказана у некоректному форматі");
        }

        if (p < 0m)
        {
            return Result<OrderLine>.Fail("Ціна не може бути від’ємною");
        }

        return Result<OrderLine>.Ok(new OrderLine(sku, q, p));
    }
}
