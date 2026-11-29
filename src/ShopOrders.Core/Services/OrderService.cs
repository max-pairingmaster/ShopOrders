using System.IO;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using ShopOrders.Core.Abstractions;
using ShopOrders.Core.Domain;
using ShopOrders.Core.Errors;

namespace ShopOrders.Core.Services;

/// <summary>
/// Прикладний сервіс обробки замовлень із захистом від помилок та структурованим логуванням.
/// </summary>
public sealed class OrderService
{
    private readonly IOrderRepository _repository;
    private readonly IPricingPolicy _pricing;
    private readonly ILogger<OrderService> _log;

    public OrderService(
        IOrderRepository repository,
        IPricingPolicy pricing,
        ILogger<OrderService>? logger = null)
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(pricing);

        _repository = repository;
        _pricing = pricing;
        _log = logger ?? NullLogger<OrderService>.Instance;
    }

    public void Place(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        _repository.Add(order);
        _log.LogInformation("Замовлення {OrderId} збережено у сховищі", order.Id);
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

    /// <summary>
    /// Додає позицію до замовлення за ідентифікатором (барикада: приймає типізовані дані).
    /// </summary>
    public void AddLine(int orderId, OrderLine line)
    {
        ArgumentNullException.ThrowIfNull(line);

        var order = _repository.GetById(orderId)
            ?? throw new DomainRuleException("order.exists", $"Замовлення {orderId} не знайдено");

        if (order.Status != OrderStatus.New)
        {
            throw new DomainRuleException("order.editable", "Редагувати можна лише нове замовлення");
        }

        order.AddLine(line);
        _log.LogDebug("До замовлення {OrderId} додано товар {Sku}", orderId, line.Sku);
    }

    /// <summary>
    /// Проводить оплату замовлення з перевіркою правил та структурованим журналом.
    /// </summary>
    public void Pay(int orderId, decimal amount)
    {
        using var scope = _log.BeginScope("Order:{OrderId}", orderId);
        _log.LogDebug("Початок оплати, сума {Amount}", amount);

        var order = _repository.GetById(orderId)
            ?? throw new DomainRuleException("order.exists", $"Замовлення {orderId} не знайдено");

        if (order.Status != OrderStatus.New)
        {
            throw new DomainRuleException("order.payable", $"Стан {order.Status} не дозволяє оплату");
        }

        decimal total = TotalOf(order);
        if (amount < total)
        {
            throw new DomainRuleException("order.amount", $"Сплачено {amount}, треба {total}");
        }

        if (amount > total)
        {
            _log.LogWarning("Переплата {Extra}", amount - total);
        }

        order.Pay();
        _log.LogInformation("Оплачено на {Amount}", amount);
    }

    /// <summary>
    /// Безпечне завантаження замовлення (виправлений антипатерн 1: без проковтування винятків).
    /// </summary>
    /// <returns></returns>
    public Order? Load(int orderId)
    {
        return _repository.GetById(orderId);
    }

    /// <summary>
    /// Скасування замовлення (виправлені антипатерни 2 та 3: конкретний catch, збереження стека throw;).
    /// </summary>
    public void Cancel(int orderId, string reason)
    {
        using var scope = _log.BeginScope("Order:{OrderId}", orderId);
        try
        {
            var order = _repository.GetById(orderId)
                ?? throw new DomainRuleException("order.exists", $"Замовлення {orderId} не знайдено");

            order.Cancel();
            _log.LogInformation("Замовлення {OrderId} скасовано, причина: {Reason}", orderId, reason);
        }
        catch (IOException ex)
        {
            _log.LogError(ex, "Збій сховища для замовлення {OrderId}", orderId);
            throw; // збереження початкового стека викликів
        }
    }

    /// <summary>
    /// Підрахунок коректних кількостей (виправлений антипатерн 4: int.TryParse замість try/catch).
    /// </summary>
    /// <returns></returns>
    public static int CountValidQuantities(string[] rows)
    {
        ArgumentNullException.ThrowIfNull(rows);

        var valid = 0;
        foreach (var row in rows)
        {
            if (int.TryParse(row, out var q) && q > 0)
            {
                valid++;
            }
        }

        return valid;
    }
}
