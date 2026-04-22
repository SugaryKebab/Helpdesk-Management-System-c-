using helpdeskmanagement.DTOs.Team;
using helpdeskmanagement.Helpers;
using helpdeskmanagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace helpdeskmanagement.Controllers;

[ApiController]
[Route("api/teams")]
[Authorize(Roles = "Admin")]
public class TeamsController : ControllerBase
{
    private readonly ITeamService _service;
    public TeamsController(ITeamService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] TeamCreateRequest request)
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
        var team = await _service.GetAsync(id, User.GetOrgId());
        return team == null ? NotFound() : Ok(team);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] TeamUpdateRequest request)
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

    [HttpPost("{id:guid}/members")]
    public async Task<IActionResult> AddMember(Guid id, [FromBody] TeamMemberRequest request)
    {
        var ok = await _service.AddMemberAsync(id, User.GetOrgId(), request.UserId);
        return ok ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}/members/{userId:guid}")]
    public async Task<IActionResult> RemoveMember(Guid id, Guid userId)
    {
        var ok = await _service.RemoveMemberAsync(id, User.GetOrgId(), userId);
        return ok ? NoContent() : NotFound();
    }
}
