namespace helpdeskmanagement.Models;

public class Category
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrgId { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid? ParentId { get; set; }

    public Organization? Organization { get; set; }
    public Category? Parent { get; set; }
}
