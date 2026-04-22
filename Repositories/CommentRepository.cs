using helpdeskmanagement.Data;
using helpdeskmanagement.Models;
using Microsoft.EntityFrameworkCore;

namespace helpdeskmanagement.Repositories;

public class CommentRepository : ICommentRepository
{
    private readonly HelpdeskDbContext _db;
    public CommentRepository(HelpdeskDbContext db) => _db = db;

    public Task<TicketComment?> GetByIdAsync(Guid id, Guid orgId) =>
        _db.TicketComments.FirstOrDefaultAsync(c => c.Id == id && c.OrgId == orgId);

    public Task<List<TicketComment>> GetByTicketAsync(Guid ticketId, Guid orgId) =>
        _db.TicketComments.AsNoTracking()
            .Where(c => c.TicketId == ticketId && c.OrgId == orgId)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync();

    public async Task<TicketComment> AddAsync(TicketComment comment)
    {
        await _db.TicketComments.AddAsync(comment);
        return comment;
    }

    public Task DeleteAsync(TicketComment comment)
    {
        _db.TicketComments.Remove(comment);
        return Task.CompletedTask;
    }

    public Task<int> SaveChangesAsync() => _db.SaveChangesAsync();
}
