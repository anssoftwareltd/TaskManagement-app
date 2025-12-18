using FullstackApp.Models.Domain.Enums;

namespace FullstackApp.Models.DTOs;

/// <summary>
/// Data Transfer Object for user creation and updates
/// Used for user management operations by administrators
/// Separates API contracts from domain models
/// </summary>
/// <remarks>
/// This DTO excludes auto-generated and system-managed fields like:
/// - CreatedDate (set automatically when user is created)
/// - LastLoginDate (managed by authentication service)
/// Ready for use with REST API endpoints.
/// </remarks>
public class UserDto
{
    /// <summary>
    /// User ID - only populated for update operations
    /// Null when creating a new user
    /// </summary>
    public int? Id { get; set; }

    /// <summary>
    /// Username for login
    /// Required - must be unique across all users
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// User's email address
    /// Required - should be valid email format
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// User's full display name
    /// Required - shown in UI and task assignments
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// User's role (User or Administrator)
    /// Required - determines access permissions
    /// Only administrators can set this field
    /// </summary>
    public UserRole Role { get; set; }

    /// <summary>
    /// Whether the user account is active
    /// Required - defaults to true for new users
    /// Administrators can deactivate users without deleting them
    /// </summary>
    public bool IsActive { get; set; } = true;
}
