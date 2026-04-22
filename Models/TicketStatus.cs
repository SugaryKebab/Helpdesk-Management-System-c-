namespace helpdeskmanagement.Models;

public class TicketStatus
{
    public byte Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public bool IsFinal { get; set; }
    public short SortOrder { get; set; }
}
