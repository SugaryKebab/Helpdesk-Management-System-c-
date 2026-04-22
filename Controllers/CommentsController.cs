using helpdeskmanagement.DTOs.Comment;
using helpdeskmanagement.Helpers;
using helpdeskmanagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace helpdeskmanagement.Controllers;

[ApiController]
[Route("api/comments")]
[Authorize]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _service;
    public CommentsController(ICommentService service) => _service = service;

    [HttpPost]
    [Authorize(Roles = "Admin,Agent,User")]
    public async Task<IActionResult> Create([FromBody] CommentCreateRequest request)
    {
        var created = await _service.CreateAsync(User.GetOrgId(), User.GetUserId(), User.GetRole(), request);
        return created == null
            ? NotFound(new { message = "Ticket not found or access denied." })
            : CreatedAtAction(nameof(GetByTicket), new { ticketId = created.TicketId }, created);
    }

    [HttpGet("ticket/{ticketId:guid}")]
    [Authorize(Roles = "Admin,Agent,User")]
    public async Task<IActionResult> GetByTicket(Guid ticketId) =>
        Ok(await _service.GetByTicketAsync(ticketId, User.GetOrgId(), User.GetUserId(), User.GetRole()));

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var ok = await _service.DeleteAsync(id, User.GetOrgId());
        return ok ? NoContent() : NotFound();
    }
}
