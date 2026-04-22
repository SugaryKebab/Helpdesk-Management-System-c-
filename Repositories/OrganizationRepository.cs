using helpdeskmanagement.Data;
using helpdeskmanagement.Models;
using Microsoft.EntityFrameworkCore;

namespace helpdeskmanagement.Repositories;

public class OrganizationRepository : IOrganizationRepository
{
    private readonly HelpdeskDbContext _db;
    public OrganizationRepository(HelpdeskDbContext db) => _db = db;

    public Task<Organization?> GetByIdAsync(Guid id) =>
        _db.Organizations.FirstOrDefaultAsync(o => o.Id == id);

    public Task<List<Organization>> GetAllAsync() =>
        _db.Organizations.AsNoTracking().ToListAsync();

    public Task<List<Organization>> SearchAsync(string keyword) =>
        _db.Organizations.AsNoTracking()
            .Where(o => EF.Functions.Like(o.Name, $"%{keyword}%"))
            .ToListAsync();

    public async Task<Organization> AddAsync(Organization org)
    {
        await _db.Organizations.AddAsync(org);
        return org;
    }

    public Task UpdateAsync(Organization org)
    {
        _db.Organizations.Update(org);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Organization org)
    {
        _db.Organizations.Remove(org);
        return Task.CompletedTask;
    }

    public Task<int> SaveChangesAsync() => _db.SaveChangesAsync();
}
