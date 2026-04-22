namespace helpdeskmanagement.Models;

public class Ticket
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrgId { get; set; }
    public Guid RequesterId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public byte StatusId { get; set; } = 1;
    public byte PriorityId { get; set; } = 1;
    public Guid? CategoryId { get; set; }
    public Guid? AssignedUserId { get; set; }
    public Guid? AssignedTeamId { get; set; }
    public bool IsInternal { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ClosedAt { get; set; }

    public Organization? Organization { get; set; }
    public AppUser? Requester { get; set; }
    public AppUser? AssignedUser { get; set; }
    public Team? AssignedTeam { get; set; }
    public Category? Category { get; set; }
    public TicketStatus? Status { get; set; }
    public Priority? Priority { get; set; }
    public ICollection<TicketComment> Comments { get; set; } = new List<TicketComment>();
}
