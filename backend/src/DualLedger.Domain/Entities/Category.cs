namespace DualLedger.Domain.Entities;

public sealed class Category
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = default!;
    public string? Icon { get; private set; }
    public Guid? ParentCategoryId { get; private set; }

    private Category() { }

    public Category(string name, string? icon = null, Guid? parentCategoryId = null)
    {
        Id = Guid.NewGuid();
        Name = name;
        Icon = icon;
        ParentCategoryId = parentCategoryId;
    }
}
