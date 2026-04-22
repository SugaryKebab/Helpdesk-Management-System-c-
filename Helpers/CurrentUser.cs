using System.Security.Claims;
using helpdeskmanagement.Models;

namespace helpdeskmanagement.Helpers;

public static class CurrentUser
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var raw = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(raw, out var id) ? id : Guid.Empty;
    }

    public static Guid GetOrgId(this ClaimsPrincipal user)
    {
        var raw = user.FindFirst("org_id")?.Value;
        return Guid.TryParse(raw, out var id) ? id : Guid.Empty;
    }

    public static UserRole GetRole(this ClaimsPrincipal user)
    {
        var raw = user.FindFirstValue(ClaimTypes.Role);
        return Enum.TryParse<UserRole>(raw, out var r) ? r : UserRole.User;
    }
}
