using helpdeskmanagement.DTOs.Ticket;
using helpdeskmanagement.Models;
using helpdeskmanagement.Repositories;

namespace helpdeskmanagement.Services;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _repo;
    public TicketService(ITicketRepository repo) => _repo = repo;

    public async Task<TicketResponse> CreateAsync(Guid orgId, Guid requesterId, TicketCreateRequest request)
    {
        var ticket = new Ticket
        {
            Id = Guid.NewGuid(),
            OrgId = orgId,
            RequesterId = requesterId,
            Subject = request.Subject,
            Body = request.Body,
            StatusId = 1,
            PriorityId = request.PriorityId,
            CategoryId = request.CategoryId,
            IsInternal = request.IsInternal,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        await _repo.AddAsync(ticket);
        await _repo.SaveChangesAsync();
        return Map(ticket);
    }

    public async Task<TicketResponse?> GetAsync(Guid id, Guid orgId)
    {
        var t = await _repo.GetByIdAsync(id, orgId);
        return t == null ? null : Map(t);
    }

    public async Task<List<TicketResponse>> GetByOrgAsync(Guid orgId) =>
        (await _repo.GetByOrgAsync(orgId)).Select(Map).ToList();

    public async Task<List<TicketResponse>> GetMineAsync(Guid orgId, Guid requesterId) =>
        (await _repo.GetByRequesterAsync(requesterId, orgId)).Select(Map).ToList();

    public async Task<TicketResponse?> UpdateAsync(Guid id, Guid orgId, TicketUpdateRequest request)
    {
        var t = await _repo.GetByIdAsync(id, orgId);
        if (t == null) return null;

        if (request.Subject != null) t.Subject = request.Subject;
        if (request.Body != null) t.Body = request.Body;
        if (request.StatusId.HasValue) t.StatusId = request.StatusId.Value;
        if (request.PriorityId.HasValue) t.PriorityId = request.PriorityId.Value;
        if (request.CategoryId.HasValue) t.CategoryId = request.CategoryId;
        if (request.IsInternal.HasValue) t.IsInternal = request.IsInternal.Value;
        t.UpdatedAt = DateTime.UtcNow;

        await _repo.UpdateAsync(t);
        await _repo.SaveChangesAsync();
        return Map(t);
    }

    public async Task<TicketResponse?> AssignAsync(Guid id, Guid orgId, TicketAssignRequest request)
    {
        var t = await _repo.GetByIdAsync(id, orgId);
        if (t == null) return null;

        t.AssignedUserId = request.AssignedUserId;
        t.AssignedTeamId = request.AssignedTeamId;
        t.UpdatedAt = DateTime.UtcNow;

        await _repo.UpdateAsync(t);
        await _repo.SaveChangesAsync();
        return Map(t);
    }

    public async Task<bool> DeleteAsync(Guid id, Guid orgId)
    {
        var t = await _repo.GetByIdAsync(id, orgId);
        if (t == null) return false;
        await _repo.DeleteAsync(t);
        await _repo.SaveChangesAsync();
        return true;
    }

    private static TicketResponse Map(Ticket t) => new()
    {
        Id = t.Id,
        OrgId = t.OrgId,
        RequesterId = t.RequesterId,
        Subject = t.Subject,
        Body = t.Body,
        StatusId = t.StatusId,
        PriorityId = t.PriorityId,
        CategoryId = t.CategoryId,
        AssignedUserId = t.AssignedUserId,
        AssignedTeamId = t.AssignedTeamId,
        IsInternal = t.IsInternal,
        CreatedAt = t.CreatedAt,
        UpdatedAt = t.UpdatedAt,
        ClosedAt = t.ClosedAt
    };
}
