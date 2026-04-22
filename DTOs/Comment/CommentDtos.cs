using System.ComponentModel.DataAnnotations;

namespace helpdeskmanagement.DTOs.Comment;

public class CommentResponse
{
    public Guid Id { get; set; }
    public Guid OrgId { get; set; }
    public Guid TicketId { get; set; }
    public Guid AuthorId { get; set; }
    public string Body { get; set; } = string.Empty;
    public bool IsInternal { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CommentCreateRequest
{
    [Required]
    public Guid TicketId { get; set; }

    [Required]
    public string Body { get; set; } = string.Empty;

    public bool IsInternal { get; set; } = false;
}
