using helpdeskmanagement.DTOs.Team;
using helpdeskmanagement.Models;
using helpdeskmanagement.Repositories;

namespace helpdeskmanagement.Services;

public class TeamService : ITeamService
{
    private readonly ITeamRepository _teams;
    private readonly IUserRepository _users;

    public TeamService(ITeamRepository teams, IUserRepository users)
    {
        _teams = teams;
        _users = users;
    }

    public async Task<TeamResponse> CreateAsync(Guid orgId, TeamCreateRequest request)
    {
        var team = new Team
        {
            Id = Guid.NewGuid(),
            OrgId = orgId,
            Name = request.Name,
            CreatedAt = DateTime.UtcNow
        };
        await _teams.AddAsync(team);
        await _teams.SaveChangesAsync();
        return Map(team);
    }

    public async Task<TeamResponse?> GetAsync(Guid id, Guid orgId)
    {
        var team = await _teams.GetByIdAsync(id, orgId);
        return team == null ? null : Map(team);
    }

    public async Task<List<TeamResponse>> GetByOrgAsync(Guid orgId) =>
        (await _teams.GetByOrgAsync(orgId)).Select(Map).ToList();

    public async Task<TeamResponse?> UpdateAsync(Guid id, Guid orgId, TeamUpdateRequest request)
    {
        var team = await _teams.GetByIdAsync(id, orgId);
        if (team == null) return null;
        team.Name = request.Name;
        await _teams.UpdateAsync(team);
        await _teams.SaveChangesAsync();
        return Map(team);
    }

    public async Task<bool> DeleteAsync(Guid id, Guid orgId)
    {
        var team = await _teams.GetByIdAsync(id, orgId);
        if (team == null) return false;
        await _teams.DeleteAsync(team);
        await _teams.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AddMemberAsync(Guid teamId, Guid orgId, Guid userId)
    {
        var team = await _teams.GetByIdAsync(teamId, orgId);
        if (team == null) return false;
        if (!await _users.ExistsAsync(userId)) return false;
        if (await _teams.GetMemberAsync(teamId, userId) != null) return true;

        await _teams.AddMemberAsync(new TeamMember { TeamId = teamId, UserId = userId });
        await _teams.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemoveMemberAsync(Guid teamId, Guid orgId, Guid userId)
    {
        var team = await _teams.GetByIdAsync(teamId, orgId);
        if (team == null) return false;

        var member = await _teams.GetMemberAsync(teamId, userId);
        if (member == null) return false;

        await _teams.RemoveMemberAsync(member);
        await _teams.SaveChangesAsync();
        return true;
    }

    private static TeamResponse Map(Team t) => new()
    {
        Id = t.Id,
        OrgId = t.OrgId,
        Name = t.Name,
        CreatedAt = t.CreatedAt,
        MemberIds = t.Members?.Select(m => m.UserId).ToList() ?? new List<Guid>()
    };
}
