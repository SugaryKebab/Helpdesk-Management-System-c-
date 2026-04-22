using helpdeskmanagement.Models;

namespace helpdeskmanagement.Repositories;

public interface IUserRepository
{
    Task<AppUser?> GetByEmailAsync(string email);
    Task<AppUser?> GetByIdAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
    Task<AppUser> AddAsync(AppUser user);
    Task<int> SaveChangesAsync();
}
