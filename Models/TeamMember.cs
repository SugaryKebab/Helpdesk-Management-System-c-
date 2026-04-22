namespace helpdeskmanagement.Models;

public class TeamMember
{
    public Guid TeamId { get; set; }
    public Guid UserId { get; set; }

    public Team? Team { get; set; }
    public AppUser? User { get; set; }
}
