using helpdeskmanagement.DTOs.Organization;
using helpdeskmanagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace helpdeskmanagement.Controllers;

[ApiController]
[Route("api/organizations")]
[Authorize(Roles = "SuperAdmin")]
public class OrganizationsController : ControllerBase
{
    private readonly IOrganizationService _service;
    public OrganizationsController(IOrganizationService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] OrganizationCreateRequest request)
    {
        var created = await _service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return BadRequest(new { message = "keyword is required." });
        return Ok(await _service.SearchAsync(keyword));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var org = await _service.GetAsync(id);
        return org == null ? NotFound() : Ok(org);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] OrganizationUpdateRequest request)
    {
        var updated = await _service.UpdateAsync(id, request);
        return updated == null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var ok = await _service.DeleteAsync(id);
        return ok ? NoContent() : NotFound();
    }
}
