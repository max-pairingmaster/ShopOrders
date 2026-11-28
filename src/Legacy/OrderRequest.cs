using System.Collections.Generic;

namespace ShopOrders.Legacy;

public sealed record OrderRequest(
    int DocId,
    Customer Client,
    IReadOnlyList<LineItem>? Items,
    DocState State,
    string Currency,
    bool SendMail);
