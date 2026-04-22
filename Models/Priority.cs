namespace helpdeskmanagement.Models;

public class Priority
{
    public byte Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public short SortOrder { get; set; }
}
