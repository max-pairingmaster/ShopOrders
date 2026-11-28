namespace ShopOrders.Core.Legacy;

/// <summary>
/// Заглушка файлового сховища для успадкованого коду.
/// </summary>
public class FileOrderStore
{
    /// <summary>Зберігає замовлення у файл.</summary>
    public virtual void SaveToFile(LegacyOrder order, string path)
    {
        // Симуляція збереження
        _ = order;
        _ = path;
    }
}

/// <summary>
/// Заглушка SMTP поштового клієнта для успадкованого коду.
/// </summary>
public class SmtpMailer
{
    /// <summary>Відправляє email повідомлення.</summary>
    public virtual void Send(string recipientEmail, string subject, string body)
    {
        // Симуляція відправки email
        _ = recipientEmail;
        _ = subject;
        _ = body;
    }
}
