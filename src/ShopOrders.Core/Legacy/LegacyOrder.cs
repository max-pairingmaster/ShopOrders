namespace ShopOrders.Core.Legacy;

/// <summary>
/// Успадкована позиція замовлення (відкриті сетери, відсутність інкапсуляції).
/// </summary>
public class LegacyLine
{
    /// <summary>Артикул товару.</summary>
    public string Sku { get; set; } = string.Empty;

    /// <summary>Кількість одиниць.</summary>
    public int Quantity { get; set; }

    /// <summary>Ціна за одиницю.</summary>
    public decimal UnitPrice { get; set; }
}

/// <summary>
/// Успадкований клас замовлення з відкритими даними.
/// </summary>
public class LegacyOrder
{
    /// <summary>Ідентифікатор.</summary>
    public int Id { get; set; }

    /// <summary>Числовий статус.</summary>
    public int Status { get; set; }

    /// <summary>Підсумкова сума.</summary>
    public decimal Total { get; set; }

    /// <summary>Електронна пошта.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Відкритий список позицій.</summary>
    public List<LegacyLine> Lines { get; set; } = new();

    /// <summary>Віртуальний метод додавання позиції.</summary>
    public virtual void AddLine(LegacyLine line) => Lines.Add(line);
}

/// <summary>
/// Успадкований архівний клас із грубим порушенням LSP (кидає виняток у нащадку).
/// </summary>
public class LegacyArchivedOrder : LegacyOrder
{
    /// <summary>Ініціалізує архівне замовлення.</summary>
    public LegacyArchivedOrder(int id) => Id = id;

    /// <summary>Порушення контракту LSP: звуження базового типу.</summary>
    public override void AddLine(LegacyLine line)
    {
        throw new NotSupportedException("Архів змінювати не можна");
    }
}
