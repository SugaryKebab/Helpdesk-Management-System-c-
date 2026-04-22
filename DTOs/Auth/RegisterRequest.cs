using System.ComponentModel.DataAnnotations;
using helpdeskmanagement.Models;

namespace helpdeskmanagement.DTOs.Auth;

public class RegisterRequest
{
    [Required]
    public Guid OrgId { get; set; }

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string Password { get; set; } = string.Empty;

    [Required, MaxLength(45)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(45)]
    public string LastName { get; set; } = string.Empty;

    public UserRole UserRole { get; set; } = UserRole.User;
}
