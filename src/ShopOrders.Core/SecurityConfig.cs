namespace ShopOrders.Core;

// Безпечне отримання секретів та ключів доступу із середовища.
public static class SecurityConfig
{
    public static string ApiKey()
    {
        var key = Environment.GetEnvironmentVariable("SHOPORDERS_API_KEY");
        if (string.IsNullOrWhiteSpace(key))
        {
            throw new InvalidOperationException("Не задано змінну SHOPORDERS_API_KEY.");
        }

        return key;
    }
}
