using helpdeskmanagement.DTOs.Auth;

namespace helpdeskmanagement.Services;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request);
    Task<LoginResponse> RegisterAsync(RegisterRequest request);
}
