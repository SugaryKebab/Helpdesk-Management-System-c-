using helpdeskmanagement.Models;

namespace helpdeskmanagement.Helpers;

public interface IJwtTokenService
{
    (string token, DateTime expiresAt) GenerateToken(AppUser user);
}
