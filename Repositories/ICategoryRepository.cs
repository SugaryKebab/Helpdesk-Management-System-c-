using helpdeskmanagement.Models;

namespace helpdeskmanagement.Repositories;

public interface ICategoryRepository
{
    Task<Category?> GetByIdAsync(Guid id, Guid orgId);
    Task<List<Category>> GetByOrgAsync(Guid orgId);
    Task<Category> AddAsync(Category cat);
    Task UpdateAsync(Category cat);
    Task DeleteAsync(Category cat);
    Task<int> SaveChangesAsync();
}
