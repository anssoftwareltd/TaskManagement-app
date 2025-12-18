namespace FullstackApp.Models.Domain.Enums;

/// <summary>
/// User permission levels
/// Controls access to features and data within the application
/// Used for role-based access control (RBAC)
/// </summary>
public enum UserRole
{
    /// <summary>
    /// Regular user role
    /// Can manage their own tasks and tasks assigned to them
    /// Cannot access administrative features or other users' data
    /// </summary>
    User = 0,

    /// <summary>
    /// Administrator role
    /// Has full access to all tasks and users
    /// Can manage user accounts and access all administrative features
    /// Can view and modify any task in the system
    /// </summary>
    Administrator = 1
}
