using helpdeskmanagement.DTOs.Ticket;
using helpdeskmanagement.Helpers;
using helpdeskmanagement.Models;
using helpdeskmanagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace helpdeskmanagement.Controllers;

[ApiController]
[Route("api/tickets")]
[Authorize]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _service;
    public TicketsController(ITicketService service) => _service = service;

    [HttpPost]
    [Authorize(Roles = "Admin,Agent,User")]
    public async Task<IActionResult> Create([FromBody] TicketCreateRequest request)
    {
        var created = await _service.CreateAsync(User.GetOrgId(), User.GetUserId(), request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Agent")]
    public async Task<IActionResult> GetAll() =>
        Ok(await _service.GetByOrgAsync(User.GetOrgId()));

    [HttpGet("my")]
    [Authorize(Roles = "Admin,Agent,User")]
    public async Task<IActionResult> GetMine() =>
        Ok(await _service.GetMineAsync(User.GetOrgId(), User.GetUserId()));

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Admin,Agent,User")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var ticket = await _service.GetAsync(id, User.GetOrgId());
        if (ticket == null) return NotFound();

        var role = User.GetRole();
        if (role == UserRole.User && ticket.RequesterId != User.GetUserId())
            return Forbid();

        return Ok(ticket);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] TicketUpdateRequest request)
    {
        var updated = await _service.UpdateAsync(id, User.GetOrgId(), request);
        return updated == null ? NotFound() : Ok(updated);
    }

    [HttpPost("{id:guid}/assign")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Assign(Guid id, [FromBody] TicketAssignRequest request)
    {
        var updated = await _service.AssignAsync(id, User.GetOrgId(), request);
        return updated == null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var ok = await _service.DeleteAsync(id, User.GetOrgId());
        return ok ? NoContent() : NotFound();
    }
}
