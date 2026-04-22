using helpdeskmanagement.Data;
using helpdeskmanagement.Models;
using Microsoft.EntityFrameworkCore;

namespace helpdeskmanagement.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly HelpdeskDbContext _db;
    public TicketRepository(HelpdeskDbContext db) => _db = db;

    public Task<Ticket?> GetByIdAsync(Guid id, Guid orgId) =>
        _db.Tickets.FirstOrDefaultAsync(t => t.Id == id && t.OrgId == orgId);

    public Task<List<Ticket>> GetByOrgAsync(Guid orgId) =>
        _db.Tickets.AsNoTracking().Where(t => t.OrgId == orgId).ToListAsync();

    public Task<List<Ticket>> GetByRequesterAsync(Guid requesterId, Guid orgId) =>
        _db.Tickets.AsNoTracking()
            .Where(t => t.RequesterId == requesterId && t.OrgId == orgId)
            .ToListAsync();

    public async Task<Ticket> AddAsync(Ticket ticket)
    {
        await _db.Tickets.AddAsync(ticket);
        return ticket;
    }

    public Task UpdateAsync(Ticket ticket)
    {
        _db.Tickets.Update(ticket);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Ticket ticket)
    {
        _db.Tickets.Remove(ticket);
        return Task.CompletedTask;
    }

    public Task<int> SaveChangesAsync() => _db.SaveChangesAsync();
}
