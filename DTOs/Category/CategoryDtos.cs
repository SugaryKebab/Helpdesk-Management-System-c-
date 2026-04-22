using System.ComponentModel.DataAnnotations;

namespace helpdeskmanagement.DTOs.Category;

public class CategoryResponse
{
    public Guid Id { get; set; }
    public Guid OrgId { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid? ParentId { get; set; }
}

public class CategoryCreateRequest
{
    [Required, MaxLength(255)]
    public string Name { get; set; } = string.Empty;
    public Guid? ParentId { get; set; }
}

public class CategoryUpdateRequest
{
    [Required, MaxLength(255)]
    public string Name { get; set; } = string.Empty;
    public Guid? ParentId { get; set; }
}
