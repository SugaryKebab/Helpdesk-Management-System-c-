using helpdeskmanagement.DTOs.Category;

namespace helpdeskmanagement.Services;

public interface ICategoryService
{
    Task<CategoryResponse> CreateAsync(Guid orgId, CategoryCreateRequest request);
    Task<CategoryResponse?> GetAsync(Guid id, Guid orgId);
    Task<List<CategoryResponse>> GetByOrgAsync(Guid orgId);
    Task<CategoryResponse?> UpdateAsync(Guid id, Guid orgId, CategoryUpdateRequest request);
    Task<bool> DeleteAsync(Guid id, Guid orgId);
}
