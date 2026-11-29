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
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(fullName);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);

        if (!email.Contains('@'))
        {
            throw new ArgumentException("Некоректний формат email", nameof(email));
        }

        Id = id;
        FullName = fullName;
        Email = email;
    }

    /// <summary>
    /// Gets ідентифікатор клієнта.
    /// </summary>
    public int Id { get; }

    /// <summary>
    /// Gets повне ім'я клієнта.
    /// </summary>
    public string FullName { get; }

    /// <summary>
    /// Gets електронна пошта клієнта.
    /// </summary>
    public string Email { get; }

    /// <summary>
    /// Gets a value indicating whether ознака постійного клієнта.
    /// </summary>
    public bool IsRegular { get; init; }
}
