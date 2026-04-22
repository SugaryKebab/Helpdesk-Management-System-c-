using helpdeskmanagement.Data;
using helpdeskmanagement.Models;
using Microsoft.EntityFrameworkCore;

namespace helpdeskmanagement.Repositories;

public class UserRepository : IUserRepository
{
    private readonly HelpdeskDbContext _db;
    public UserRepository(HelpdeskDbContext db) => _db = db;

    public Task<AppUser?> GetByEmailAsync(string email) =>
        _db.AppUsers.FirstOrDefaultAsync(u => u.Email == email);

    public Task<AppUser?> GetByIdAsync(Guid id) =>
        _db.AppUsers.FirstOrDefaultAsync(u => u.Id == id);

    public Task<bool> ExistsAsync(Guid id) =>
        _db.AppUsers.AnyAsync(u => u.Id == id);

    public async Task<AppUser> AddAsync(AppUser user)
    {
        await _db.AppUsers.AddAsync(user);
        return user;
    }

    public Task<int> SaveChangesAsync() => _db.SaveChangesAsync();
}
