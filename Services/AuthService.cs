using helpdeskmanagement.DTOs.Auth;
using helpdeskmanagement.Helpers;
using helpdeskmanagement.Models;
using helpdeskmanagement.Repositories;

namespace helpdeskmanagement.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IOrganizationRepository _orgs;
    private readonly IJwtTokenService _jwt;

    public AuthService(IUserRepository users, IOrganizationRepository orgs, IJwtTokenService jwt)
    {
        _users = users;
        _orgs = orgs;
        _jwt = jwt;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _users.GetByEmailAsync(request.Email);
        if (user == null || !user.IsActive) return null;
        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.Password)) return null;

        var (token, expiresAt) = _jwt.GenerateToken(user);
        return new LoginResponse
        {
            Token = token,
            ExpiresAt = expiresAt,
            UserId = user.Id,
            OrgId = user.OrgId,
            Email = user.Email,
            Role = user.UserRole.ToString(),
            FullName = $"{user.FirstName} {user.LastName}"
        };
    }

    public async Task<LoginResponse> RegisterAsync(RegisterRequest request)
    {
        var existing = await _users.GetByEmailAsync(request.Email);
        if (existing != null) throw new InvalidOperationException("Email already registered.");

        var org = await _orgs.GetByIdAsync(request.OrgId);
        if (org == null) throw new InvalidOperationException($"Organization '{request.OrgId}' does not exist.");

        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            OrgId = request.OrgId,
            Email = request.Email,
            Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
            FirstName = request.FirstName,
            LastName = request.LastName,
            UserRole = request.UserRole,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _users.AddAsync(user);
        await _users.SaveChangesAsync();

        var (token, expiresAt) = _jwt.GenerateToken(user);
        return new LoginResponse
        {
            Token = token,
            ExpiresAt = expiresAt,
            UserId = user.Id,
            OrgId = user.OrgId,
            Email = user.Email,
            Role = user.UserRole.ToString(),
            FullName = $"{user.FirstName} {user.LastName}"
        };
    }
}
