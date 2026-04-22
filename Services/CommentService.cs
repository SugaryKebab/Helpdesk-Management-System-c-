using helpdeskmanagement.DTOs.Comment;
using helpdeskmanagement.Models;
using helpdeskmanagement.Repositories;

namespace helpdeskmanagement.Services;

public class CommentService : ICommentService
{
    private readonly ICommentRepository _comments;
    private readonly ITicketRepository _tickets;

    public CommentService(ICommentRepository comments, ITicketRepository tickets)
    {
        _comments = comments;
        _tickets = tickets;
    }

    public async Task<CommentResponse?> CreateAsync(Guid orgId, Guid authorId, UserRole role, CommentCreateRequest request)
    {
        var ticket = await _tickets.GetByIdAsync(request.TicketId, orgId);
        if (ticket == null) return null;

        if (role == UserRole.User && ticket.RequesterId != authorId) return null;

        var comment = new TicketComment
        {
            Id = Guid.NewGuid(),
            OrgId = orgId,
            TicketId = request.TicketId,
            AuthorId = authorId,
            Body = request.Body,
            IsInternal = request.IsInternal,
            CreatedAt = DateTime.UtcNow
        };
        await _comments.AddAsync(comment);
        await _comments.SaveChangesAsync();
        return Map(comment);
    }

    public async Task<List<CommentResponse>> GetByTicketAsync(Guid ticketId, Guid orgId, Guid currentUserId, UserRole role)
    {
        var ticket = await _tickets.GetByIdAsync(ticketId, orgId);
        if (ticket == null) return new List<CommentResponse>();

        if (role == UserRole.User && ticket.RequesterId != currentUserId)
            return new List<CommentResponse>();

        var list = await _comments.GetByTicketAsync(ticketId, orgId);

        if (role == UserRole.User)
            list = list.Where(c => !c.IsInternal).ToList();

        return list.Select(Map).ToList();
    }

    public async Task<bool> DeleteAsync(Guid id, Guid orgId)
    {
        var c = await _comments.GetByIdAsync(id, orgId);
        if (c == null) return false;
        await _comments.DeleteAsync(c);
        await _comments.SaveChangesAsync();
        return true;
    }

    private static CommentResponse Map(TicketComment c) => new()
    {
        Id = c.Id,
        OrgId = c.OrgId,
        TicketId = c.TicketId,
        AuthorId = c.AuthorId,
        Body = c.Body,
        IsInternal = c.IsInternal,
        CreatedAt = c.CreatedAt
    };
}
