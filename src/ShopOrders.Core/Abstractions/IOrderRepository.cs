using ShopOrders.Core.Domain;

namespace ShopOrders.Core.Abstractions;

/// <summary>
/// Вузький інтерфейс сховища замовлень (дотримання ISP).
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
    /// Отримує копію списку всіх збережених замовлень.
    /// </summary>
    /// <returns></returns>
    IReadOnlyList<Order> GetAll();
}
