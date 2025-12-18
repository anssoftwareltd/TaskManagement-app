namespace FullstackApp.Models.DTOs;

/// <summary>
/// Data Transfer Object for authentication operations
/// Used for mock authentication in current implementation
/// Can be extended for real authentication with username/password
/// </summary>
/// <remarks>
/// Current implementation: Simple user ID for role switching
/// Future with API: Will include username, password, and return JWT token
///
/// Example future structure:
/// - Request: Username + Password
/// - Response: Token + User details + Expiration
/// </remarks>
public class AuthenticationDto
{
    /// <summary>
    /// User ID for mock authentication
    /// In current implementation, directly selecting user to login as
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// Username
    /// Currently used for display only
    /// Future: Will be used for actual login validation
    /// </summary>
    public string Username { get; set; } = string.Empty;

    // Future fields when migrating to real authentication:
    // public string Password { get; set; } = string.Empty;
    // public string Token { get; set; } = string.Empty;
    // public DateTime TokenExpiration { get; set; }
}
