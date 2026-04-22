using helpdeskmanagement.Models;

namespace helpdeskmanagement.Repositories;

public interface ITicketRepository
{
    Task<Ticket?> GetByIdAsync(Guid id, Guid orgId);
    Task<List<Ticket>> GetByOrgAsync(Guid orgId);
    Task<List<Ticket>> GetByRequesterAsync(Guid requesterId, Guid orgId);
    Task<Ticket> AddAsync(Ticket ticket);
    Task UpdateAsync(Ticket ticket);
    Task DeleteAsync(Ticket ticket);
    Task<int> SaveChangesAsync();
}
