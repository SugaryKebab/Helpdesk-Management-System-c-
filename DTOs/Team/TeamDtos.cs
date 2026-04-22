using System.ComponentModel.DataAnnotations;

namespace helpdeskmanagement.DTOs.Team;

public class TeamResponse
{
    public Guid Id { get; set; }
    public Guid OrgId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<Guid> MemberIds { get; set; } = new();
}

public class TeamCreateRequest
{
    [Required, MaxLength(255)]
    public string Name { get; set; } = string.Empty;
}

public class TeamUpdateRequest
{
    [Required, MaxLength(255)]
    public string Name { get; set; } = string.Empty;
}

public class TeamMemberRequest
{
    [Required]
    public Guid UserId { get; set; }
}
