using System.Collections.Generic;

namespace ShopOrders.Domain;

/// <summary>
/// Позиція замовлення.
/// </summary>
/// <param name="Sku">Артикул товару.</param>
/// <param name="Quantity">Кількість.</param>
/// <param name="UnitPrice">Ціна за одиницю.</param>
public sealed record OrderLine(
    string Sku, int Quantity, decimal UnitPrice);

/// <summary>
/// Сутність замовлення.
/// </summary>
/// <param name="Id">Ідентифікатор замовлення.</param>
/// <param name="CustomerId">Ідентифікатор покупця.</param>
public sealed record Order(int Id, int CustomerId)
{
    /// <summary>
    /// Gets список позицій замовлення.
    /// </summary>
    public List<OrderLine> Lines { get; } = new();
}

/// <summary>
/// Інтерфейс репозиторію замовлень.
/// </summary>
public interface IOrderRepository
{
    /// <summary>
    /// Додає замовлення до сховища.
    /// </summary>
    void Add(Order order);

    /// <summary>
    /// Отримує замовлення за його ідентифікатором.
    /// </summary>
    /// <returns></returns>
    Order? GetById(int id);

    /// <summary>
    /// Фіксує зміни в сховищі.
    /// </summary>
    void Save();
}

/// <summary>
/// Інтерфейс політики розрахунку ціни позиції.
/// </summary>
public interface IPricingPolicy
{
    /// <summary>
    /// Розраховує ціну позиції замовлення.
    /// </summary>
    /// <returns></returns>
    decimal PriceOf(OrderLine line);
}
