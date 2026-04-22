using helpdeskmanagement.Data;
using helpdeskmanagement.Models;
using Microsoft.EntityFrameworkCore;

namespace helpdeskmanagement.Repositories;

public class TeamRepository : ITeamRepository
{
    private readonly HelpdeskDbContext _db;
    public TeamRepository(HelpdeskDbContext db) => _db = db;

    public Task<Team?> GetByIdAsync(Guid id, Guid orgId) =>
        _db.Teams.Include(t => t.Members).FirstOrDefaultAsync(t => t.Id == id && t.OrgId == orgId);

    public Task<List<Team>> GetByOrgAsync(Guid orgId) =>
        _db.Teams.Include(t => t.Members).AsNoTracking().Where(t => t.OrgId == orgId).ToListAsync();

    public async Task<Team> AddAsync(Team team)
    {
        await _db.Teams.AddAsync(team);
        return team;
    }

    public Task UpdateAsync(Team team)
    {
        _db.Teams.Update(team);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Team team)
    {
        _db.Teams.Remove(team);
        return Task.CompletedTask;
    }

    public async Task AddMemberAsync(TeamMember member) =>
        await _db.TeamMembers.AddAsync(member);

    public Task<TeamMember?> GetMemberAsync(Guid teamId, Guid userId) =>
        _db.TeamMembers.FirstOrDefaultAsync(m => m.TeamId == teamId && m.UserId == userId);

    public Task RemoveMemberAsync(TeamMember member)
    {
        _db.TeamMembers.Remove(member);
        return Task.CompletedTask;
    }

    public Task<int> SaveChangesAsync() => _db.SaveChangesAsync();
}
