using helpdeskmanagement.DTOs.Comment;
using helpdeskmanagement.Models;

namespace helpdeskmanagement.Services;

public interface ICommentService
{
    Task<CommentResponse?> CreateAsync(Guid orgId, Guid authorId, UserRole role, CommentCreateRequest request);
    Task<List<CommentResponse>> GetByTicketAsync(Guid ticketId, Guid orgId, Guid currentUserId, UserRole role);
    Task<bool> DeleteAsync(Guid id, Guid orgId);
}
