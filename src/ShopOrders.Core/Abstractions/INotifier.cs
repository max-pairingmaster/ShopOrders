namespace ShopOrders.Core.Abstractions;

/// <summary>
/// Вузький інтерфейс сповіщення клієнтів (ISP).
/// </summary>
public interface INotifier
{
    /// <summary>
    /// Відправляє сповіщення отримувачу.
    /// </summary>
    void Notify(string recipient, string subject, string body);
}
