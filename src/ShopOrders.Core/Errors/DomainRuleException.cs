namespace ShopOrders.Core.Errors;

/// <summary>
/// Виняток порушення бізнес-правил предметної області.
/// </summary>
public class DomainRuleException : Exception
{
    /// <summary>
    /// Gets ідентифікатор порушеного правила (наприклад, "order.exists", "order.editable").
    /// </summary>
    public string Rule { get; }

    /// <summary>
    /// Створює екземпляр винятку правила предметної області.
    /// </summary>
    public DomainRuleException(string rule, string message)
        : base(message)
    {
        Rule = rule;
    }

    /// <summary>
    /// Створює екземпляр винятку з вкладеним винятком причини.
    /// </summary>
    public DomainRuleException(string rule, string message, Exception inner)
        : base(message, inner)
    {
        Rule = rule;
    }
}
