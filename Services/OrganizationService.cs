using helpdeskmanagement.DTOs.Organization;
using helpdeskmanagement.Models;
using helpdeskmanagement.Repositories;

namespace helpdeskmanagement.Services;

public class OrganizationService : IOrganizationService
{
    private readonly IOrganizationRepository _repo;
    public OrganizationService(IOrganizationRepository repo) => _repo = repo;

    public async Task<OrganizationResponse> CreateAsync(OrganizationCreateRequest request)
    {
        var org = new Organization { Id = Guid.NewGuid(), Name = request.Name, CreatedAt = DateTime.UtcNow };
        await _repo.AddAsync(org);
        await _repo.SaveChangesAsync();
        return Map(org);
    }

    public async Task<OrganizationResponse?> GetAsync(Guid id)
    {
        var org = await _repo.GetByIdAsync(id);
        return org == null ? null : Map(org);
    }

    public async Task<List<OrganizationResponse>> GetAllAsync() =>
        (await _repo.GetAllAsync()).Select(Map).ToList();

    public async Task<List<OrganizationResponse>> SearchAsync(string keyword) =>
        (await _repo.SearchAsync(keyword)).Select(Map).ToList();

    public async Task<OrganizationResponse?> UpdateAsync(Guid id, OrganizationUpdateRequest request)
    {
        var org = await _repo.GetByIdAsync(id);
        if (org == null) return null;
        org.Name = request.Name;
        await _repo.UpdateAsync(org);
        await _repo.SaveChangesAsync();
        return Map(org);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var org = await _repo.GetByIdAsync(id);
        if (org == null) return false;
        await _repo.DeleteAsync(org);
        await _repo.SaveChangesAsync();
        return true;
    }

    private static OrganizationResponse Map(Organization o) => new()
    {
        Id = o.Id,
        Name = o.Name,
        CreatedAt = o.CreatedAt
    };
}
