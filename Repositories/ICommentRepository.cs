using helpdeskmanagement.Models;

namespace helpdeskmanagement.Repositories;

public interface ICommentRepository
{
    Task<TicketComment?> GetByIdAsync(Guid id, Guid orgId);
    Task<List<TicketComment>> GetByTicketAsync(Guid ticketId, Guid orgId);
    Task<TicketComment> AddAsync(TicketComment comment);
    Task DeleteAsync(TicketComment comment);
    Task<int> SaveChangesAsync();
}
