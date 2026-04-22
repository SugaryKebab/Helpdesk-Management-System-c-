using System.ComponentModel.DataAnnotations;

namespace helpdeskmanagement.DTOs.Organization;

public class OrganizationResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class OrganizationCreateRequest
{
    [Required, MaxLength(255)]
    public string Name { get; set; } = string.Empty;
}

public class OrganizationUpdateRequest
{
    [Required, MaxLength(255)]
    public string Name { get; set; } = string.Empty;
}
