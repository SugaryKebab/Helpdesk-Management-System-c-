using helpdeskmanagement.Data;
using helpdeskmanagement.Models;
using Microsoft.EntityFrameworkCore;

namespace helpdeskmanagement.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly HelpdeskDbContext _db;
    public CategoryRepository(HelpdeskDbContext db) => _db = db;

    public Task<Category?> GetByIdAsync(Guid id, Guid orgId) =>
        _db.Categories.FirstOrDefaultAsync(c => c.Id == id && c.OrgId == orgId);

    public Task<List<Category>> GetByOrgAsync(Guid orgId) =>
        _db.Categories.AsNoTracking().Where(c => c.OrgId == orgId).ToListAsync();

    public async Task<Category> AddAsync(Category cat)
    {
        await _db.Categories.AddAsync(cat);
        return cat;
    }

    public Task UpdateAsync(Category cat)
    {
        _db.Categories.Update(cat);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Category cat)
    {
        _db.Categories.Remove(cat);
        return Task.CompletedTask;
    }

    public Task<int> SaveChangesAsync() => _db.SaveChangesAsync();
}
