namespace FullstackApp.Models.DTOs.Api;

/// <summary>
/// Response DTO for authentication endpoints (login/register)
/// Contains user information and JWT token
/// </summary>
public class AuthResponse
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
}
