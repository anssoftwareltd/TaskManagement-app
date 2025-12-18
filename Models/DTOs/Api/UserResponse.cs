namespace FullstackApp.Models.DTOs.Api;

/// <summary>
/// Response DTO for user from API
/// Matches the API response structure
/// </summary>
public class UserResponse
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string Role { get; set; } = string.Empty;
    public DateTime? CreatedDate { get; set; }
}
