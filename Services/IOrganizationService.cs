using helpdeskmanagement.DTOs.Organization;

namespace helpdeskmanagement.Services;

public interface IOrganizationService
{
    Task<OrganizationResponse> CreateAsync(OrganizationCreateRequest request);
    Task<OrganizationResponse?> GetAsync(Guid id);
    Task<List<OrganizationResponse>> GetAllAsync();
    Task<List<OrganizationResponse>> SearchAsync(string keyword);
    Task<OrganizationResponse?> UpdateAsync(Guid id, OrganizationUpdateRequest request);
    Task<bool> DeleteAsync(Guid id);
}
