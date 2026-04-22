using helpdeskmanagement.DTOs.Category;
using helpdeskmanagement.Helpers;
using helpdeskmanagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace helpdeskmanagement.Controllers;

[ApiController]
[Route("api/categories")]
[Authorize(Roles = "Admin")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _service;
    public CategoriesController(ICategoryService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CategoryCreateRequest request)
    {
        var created = await _service.CreateAsync(User.GetOrgId(), request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpGet]
    public async Task<IActionResult> GetByOrg() =>
        Ok(await _service.GetByOrgAsync(User.GetOrgId()));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var cat = await _service.GetAsync(id, User.GetOrgId());
        return cat == null ? NotFound() : Ok(cat);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] CategoryUpdateRequest request)
    {
        var updated = await _service.UpdateAsync(id, User.GetOrgId(), request);
        return updated == null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var ok = await _service.DeleteAsync(id, User.GetOrgId());
        return ok ? NoContent() : NotFound();
    }
}
