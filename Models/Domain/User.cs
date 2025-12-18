using FullstackApp.Models.Domain.Enums;

namespace FullstackApp.Models.Domain;

/// <summary>
/// Represents an application user
/// Supports both regular users and administrators
/// Used for authentication, authorization, and task assignment
/// </summary>
public class User
{
    /// <summary>
    /// Unique identifier for the user
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Username for login and display
    /// Must be unique across all users
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// User's email address
    /// Used for communication and notifications
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// User's full display name
    /// Shown in UI and task assignments
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// User's role (User or Administrator)
    /// Determines access permissions and available features
    /// </summary>
    public UserRole Role { get; set; }

    /// <summary>
    /// Whether the user account is active
    /// Inactive users cannot login and are hidden from assignment lists
    /// Soft delete approach - allows deactivating without losing data
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// When the user account was created
    /// Used for auditing and reporting
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// Last time the user logged in
    /// Nullable - will be null until first login
    /// Updated by authentication service when user logs in
    /// </summary>
    public DateTime? LastLoginDate { get; set; }
}
