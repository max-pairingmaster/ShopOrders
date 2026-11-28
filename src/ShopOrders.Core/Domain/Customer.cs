namespace ShopOrders.Core.Domain;

/// <summary>
/// Незмінний запис довідника клієнтів із захистом інваріантів.
/// </summary>
public sealed record Customer
{
    /// <summary>
    /// Ініціалізує дані клієнта та перевіряє інваріанти.
    /// </summary>
    public Customer(int id, string fullName, string email)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id));
        }

        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException("Ім'я не може бути порожнім", nameof(fullName));
        }

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            throw new ArgumentException("Некоректний формат email", nameof(email));
        }

        Id = id;
        FullName = fullName;
        Email = email;
    }

    /// <summary>
    /// Ідентифікатор клієнта.
    /// </summary>
    public int Id { get; }

    /// <summary>
    /// Повне ім'я клієнта.
    /// </summary>
    public string FullName { get; }

    /// <summary>
    /// Електронна пошта клієнта.
    /// </summary>
    public string Email { get; }

    /// <summary>
    /// Ознака постійного клієнта.
    /// </summary>
    public bool IsRegular { get; init; }
}
