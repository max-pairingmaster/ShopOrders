namespace ShopOrders.Core.Errors;

/// <summary>
/// Тип-результат для очікуваних результатів та помилок валідації.
/// </summary>
/// <typeparam name="T">Тип значення у разі успіху.</typeparam>
public readonly struct Result<T>
{
    /// <summary>Gets a value indicating whether ознака успішного результату.</summary>
    public bool IsSuccess { get; }

    /// <summary>Gets отримане значення (якщо IsSuccess == true).</summary>
    public T? Value { get; }

    /// <summary>Gets повідомлення про помилку (якщо IsSuccess == false).</summary>
    public string Error { get; }

    private Result(bool ok, T? value, string error)
    {
        IsSuccess = ok;
        Value = value;
        Error = error;
    }

    /// <summary>Створює успішний результат.</summary>
    /// <returns></returns>
    public static Result<T> Ok(T value) => new(true, value, string.Empty);

    /// <summary>Створює неуспішний результат із поясненням.</summary>
    /// <returns></returns>
    public static Result<T> Fail(string error) => new(false, default, error);
}
