using ShopOrders.Core.Abstractions;
using ShopOrders.Core.Domain;
using ShopOrders.Core.Errors;

namespace ShopOrders.Core.Services;

/// <summary>
/// Сервіс замовлень перед виправленням антипатернів (для демонстрації аудиту ЛР 5).
/// </summary>
public sealed class OrderService
{
    private readonly IOrderRepository _repository;
    private readonly IPricingPolicy _pricing;

    public OrderService(IOrderRepository repository, IPricingPolicy pricing)
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(pricing);

        _repository = repository;
        _pricing = pricing;
    }

    public void Place(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        _repository.Add(order);
    }

    public decimal TotalOf(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        decimal total = 0m;
        foreach (var line in order.Lines)
        {
            total += _pricing.PriceOf(line);
        }

        return total;
    }

    // АНТИПАТЕРН 1: порожній catch, дефект зникає, повернення null
    public Order? Load(int orderId)
    {
        try
        {
            return _repository.GetById(orderId);
        }
        catch (Exception)
        {
        }
        return null;
    }

    // АНТИПАТЕРНИ 2 і 3: широке перехоплення catch (Exception), throw ex стирає стек
    public void Cancel(int orderId, string reason)
    {
        try
        {
            var order = _repository.GetById(orderId);
            order!.Cancel();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Щось пішло не так: " + reason);
            throw ex;
        }
    }

    // АНТИПАТЕРН 4: try/catch замість звичайної умови (винятки як керування потоком)
    public int CountValidQuantities(string[] rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        var valid = 0;
        foreach (var row in rows)
        {
            try
            {
                var q = int.Parse(row);
                if (q > 0) valid++;
            }
            catch (FormatException)
            {
                // не число — пропускаємо
            }
        }
        return valid;
    }

    // БУЛО: метод із кодами повернення (-1, -2, -3)
    public int PayWithCode(int orderId, decimal amount)
    {
        var order = _repository.GetById(orderId);
        if (order == null) return -1;
        if (order.Status != OrderStatus.New) return -2;
        if (amount < TotalOf(order)) return -3;
        order.Pay();
        return 0;
    }
}
