using helpdeskmanagement.Models;

namespace helpdeskmanagement.Repositories;

public interface IOrganizationRepository
{
    Task<Organization?> GetByIdAsync(Guid id);
    Task<List<Organization>> GetAllAsync();
    Task<List<Organization>> SearchAsync(string keyword);
    Task<Organization> AddAsync(Organization org);
    Task UpdateAsync(Organization org);
    Task DeleteAsync(Organization org);
    Task<int> SaveChangesAsync();
}
