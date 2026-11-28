namespace ShopOrders.Core.Domain;

/// <summary>
/// Стани життєвого циклу замовлення.
/// </summary>
public enum OrderStatus
{
    /// <summary>
    /// Нове замовлення (дозволено додавання позицій).
    /// </summary>
    New,

    /// <summary>
    /// Оплачене замовлення.
    /// </summary>
    Paid,

    /// <summary>
    /// Відправлене клієнту замовлення.
    /// </summary>
    Shipped,

    /// <summary>
    /// Скасоване замовлення.
    /// </summary>
    Cancelled,

    /// <summary>
    /// Повернене замовлення.
    /// </summary>
    Returned
}
