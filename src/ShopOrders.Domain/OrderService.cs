using System;
using System.Collections.Generic;

namespace ShopOrders.Domain;

/// <summary>
/// Прикладний сервіс обробки замовлень.
/// </summary>
public sealed class OrderService
{
    private readonly IOrderRepository _repository;
    private readonly IPricingPolicy _pricing;

    /// <summary>
    /// Ініціалізує новий екземпляр класу <see cref="OrderService"/>.
    /// </summary>
    /// <param name="repository">Репозиторій замовлень.</param>
    /// <param name="pricing">Політика ціноутворення.</param>
    public OrderService(IOrderRepository repository, IPricingPolicy pricing)
    {
        _repository = repository;
        _pricing = pricing;
    }

    /// <summary>
    /// Розміщує замовлення у сховищі.
    /// </summary>
    /// <param name="order">Замовлення для збереження.</param>
    /// <exception cref="InvalidOperationException">Кидається, якщо замовлення не містить позицій.</exception>
    public void Place(Order order)
    {
        if (order.Lines.Count == 0)
        {
            throw new InvalidOperationException(
                "Замовлення без позицій неможливе.");
        }

        _repository.Add(order);
        _repository.Save();
    }

    /// <summary>
    /// Обчислює загальну вартість замовлення.
    /// </summary>
    /// <param name="orderId">Ідентифікатор замовлення.</param>
    /// <returns>Загальна вартість у гривнях.</returns>
    /// <exception cref="KeyNotFoundException">Кидається, якщо замовлення не знайдено.</exception>
    public decimal TotalOf(int orderId)
    {
        Order? order = _repository.GetById(orderId);
        if (order is null)
        {
            throw new KeyNotFoundException(
                $"Замовлення {orderId} не знайдено.");
        }

        decimal total = 0m;
        foreach (OrderLine line in order.Lines)
        {
            total += _pricing.PriceOf(line);
        }

        return decimal.Round(total, 2);
    }
}
