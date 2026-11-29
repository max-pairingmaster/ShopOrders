namespace ShopOrders.Core.Legacy;

/// <summary>
/// Широкий інтерфейс, що порушує ISP (Interface Segregation Principle).
/// </summary>
public interface IOrderStore
{
    /// <summary>Додавання замовлення.</summary>
    void Add(LegacyOrder order);

    /// <summary>Отримання замовлення за Id.</summary>
    /// <returns></returns>
    LegacyOrder GetById(int id);

    /// <summary>Збереження у файл.</summary>
    void SaveToFile(LegacyOrder order, string path);

    /// <summary>Відправлення листа.</summary>
    void SendEmail(string recipientEmail, string body);

    /// <summary>Експорт у CSV.</summary>
    /// <returns></returns>
    string ExportCsv();

    /// <summary>Резервне копіювання.</summary>
    void Backup(string folder);

    /// <summary>Друк накладної.</summary>
    void PrintInvoice(LegacyOrder order);
}
