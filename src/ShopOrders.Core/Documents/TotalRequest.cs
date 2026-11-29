namespace ShopOrders.Core.Documents;

public sealed class OrderLine
{
    public string Sku { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public sealed record ClientInfo(
    string Name,
    string Email,
    bool IsRegular);

public sealed record TotalRequest(
    int DocumentId,
    ClientInfo Client,
    IReadOnlyList<OrderLine> Lines,
    DateOnly CreatedAt,
    string? CouponCode,
    DocumentStatus Status,
    decimal DeliveryPrice);

public sealed record TotalResult(
    decimal Total,
    DocumentStatus Status);
