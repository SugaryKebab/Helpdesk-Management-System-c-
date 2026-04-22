using helpdeskmanagement.Models;

namespace helpdeskmanagement.Repositories;

public interface ITeamRepository
{
    Task<Team?> GetByIdAsync(Guid id, Guid orgId);
    Task<List<Team>> GetByOrgAsync(Guid orgId);
    Task<Team> AddAsync(Team team);
    Task UpdateAsync(Team team);
    Task DeleteAsync(Team team);
    Task AddMemberAsync(TeamMember member);
    Task<TeamMember?> GetMemberAsync(Guid teamId, Guid userId);
    Task RemoveMemberAsync(TeamMember member);
    Task<int> SaveChangesAsync();
}
