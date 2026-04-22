using System.ComponentModel.DataAnnotations;

namespace helpdeskmanagement.DTOs.Ticket;

public class TicketResponse
{
    public Guid Id { get; set; }
    public Guid OrgId { get; set; }
    public Guid RequesterId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public byte StatusId { get; set; }
    public byte PriorityId { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? AssignedUserId { get; set; }
    public Guid? AssignedTeamId { get; set; }
    public bool IsInternal { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
}

public class TicketCreateRequest
{
    [Required]
    public string Subject { get; set; } = string.Empty;

    [Required]
    public string Body { get; set; } = string.Empty;

    public byte PriorityId { get; set; } = 1;
    public Guid? CategoryId { get; set; }
    public bool IsInternal { get; set; } = false;
}

public class TicketUpdateRequest
{
    public string? Subject { get; set; }
    public string? Body { get; set; }
    public byte? StatusId { get; set; }
    public byte? PriorityId { get; set; }
    public Guid? CategoryId { get; set; }
    public bool? IsInternal { get; set; }
}

public class TicketAssignRequest
{
    public Guid? AssignedUserId { get; set; }
    public Guid? AssignedTeamId { get; set; }
}
