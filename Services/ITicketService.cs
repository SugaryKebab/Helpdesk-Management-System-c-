using helpdeskmanagement.DTOs.Ticket;

namespace helpdeskmanagement.Services;

public interface ITicketService
{
    Task<TicketResponse> CreateAsync(Guid orgId, Guid requesterId, TicketCreateRequest request);
    Task<TicketResponse?> GetAsync(Guid id, Guid orgId);
    Task<List<TicketResponse>> GetByOrgAsync(Guid orgId);
    Task<List<TicketResponse>> GetMineAsync(Guid orgId, Guid requesterId);
    Task<TicketResponse?> UpdateAsync(Guid id, Guid orgId, TicketUpdateRequest request);
    Task<TicketResponse?> AssignAsync(Guid id, Guid orgId, TicketAssignRequest request);
    Task<bool> DeleteAsync(Guid id, Guid orgId);
}
