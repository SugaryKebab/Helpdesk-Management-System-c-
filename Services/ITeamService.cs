using helpdeskmanagement.DTOs.Team;

namespace helpdeskmanagement.Services;

public interface ITeamService
{
    Task<TeamResponse> CreateAsync(Guid orgId, TeamCreateRequest request);
    Task<TeamResponse?> GetAsync(Guid id, Guid orgId);
    Task<List<TeamResponse>> GetByOrgAsync(Guid orgId);
    Task<TeamResponse?> UpdateAsync(Guid id, Guid orgId, TeamUpdateRequest request);
    Task<bool> DeleteAsync(Guid id, Guid orgId);
    Task<bool> AddMemberAsync(Guid teamId, Guid orgId, Guid userId);
    Task<bool> RemoveMemberAsync(Guid teamId, Guid orgId, Guid userId);
}
