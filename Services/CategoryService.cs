using helpdeskmanagement.DTOs.Category;
using helpdeskmanagement.Models;
using helpdeskmanagement.Repositories;

namespace helpdeskmanagement.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repo;
    public CategoryService(ICategoryRepository repo) => _repo = repo;

    public async Task<CategoryResponse> CreateAsync(Guid orgId, CategoryCreateRequest request)
    {
        var cat = new Category
        {
            Id = Guid.NewGuid(),
            OrgId = orgId,
            Name = request.Name,
            ParentId = request.ParentId
        };
        await _repo.AddAsync(cat);
        await _repo.SaveChangesAsync();
        return Map(cat);
    }

    public async Task<CategoryResponse?> GetAsync(Guid id, Guid orgId)
    {
        var cat = await _repo.GetByIdAsync(id, orgId);
        return cat == null ? null : Map(cat);
    }

    public async Task<List<CategoryResponse>> GetByOrgAsync(Guid orgId) =>
        (await _repo.GetByOrgAsync(orgId)).Select(Map).ToList();

    public async Task<CategoryResponse?> UpdateAsync(Guid id, Guid orgId, CategoryUpdateRequest request)
    {
        var cat = await _repo.GetByIdAsync(id, orgId);
        if (cat == null) return null;
        cat.Name = request.Name;
        cat.ParentId = request.ParentId;
        await _repo.UpdateAsync(cat);
        await _repo.SaveChangesAsync();
        return Map(cat);
    }

    public async Task<bool> DeleteAsync(Guid id, Guid orgId)
    {
        var cat = await _repo.GetByIdAsync(id, orgId);
        if (cat == null) return false;
        await _repo.DeleteAsync(cat);
        await _repo.SaveChangesAsync();
        return true;
    }

    private static CategoryResponse Map(Category c) => new()
    {
        Id = c.Id,
        OrgId = c.OrgId,
        Name = c.Name,
        ParentId = c.ParentId
    };
}
