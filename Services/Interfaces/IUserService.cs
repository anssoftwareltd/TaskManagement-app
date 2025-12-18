using FullstackApp.Models.Domain;
using FullstackApp.Models.DTOs;

namespace FullstackApp.Services.Interfaces;

/// <summary>
/// User management operations interface
/// Handles user CRUD operations and lookups
/// Admin-only functionality for user management
/// </summary>
/// <remarks>
/// This service provides:
/// - User CRUD operations
/// - User lookups by ID or username
/// - Soft delete support (IsActive flag)
///
/// Regular users cannot access these operations
/// Only administrators can manage users via UserManagement page
/// </remarks>
public interface IUserService
{
    /// <summary>
    /// Get all active users in the system
    /// </summary>
    /// <returns>All users where IsActive is true</returns>
    /// <remarks>
    /// Inactive users are filtered out
    /// Used for dropdown lists and user selection
    /// </remarks>
    Task<List<User>> GetAllUsersAsync();

    /// <summary>
    /// Get a user by their unique ID
    /// </summary>
    /// <param name="id">User ID</param>
    /// <returns>User with matching ID, or null if not found</returns>
    Task<User?> GetUserByIdAsync(int id);

    /// <summary>
    /// Get a user by their username
    /// </summary>
    /// <param name="username">Username (case-insensitive)</param>
    /// <returns>User with matching username, or null if not found</returns>
    /// <remarks>
    /// Used by authentication service during login
    /// Username comparison is case-insensitive
    /// </remarks>
    Task<User?> GetUserByUsernameAsync(string username);

    /// <summary>
    /// Create a new user account
    /// </summary>
    /// <param name="userDto">User data from admin input</param>
    /// <returns>Newly created user with generated ID</returns>
    /// <remarks>
    /// Automatically sets:
    /// - New ID (auto-incremented)
    /// - CreatedDate (current time)
    /// - IsActive (from DTO or default true)
    /// - LastLoginDate (null until first login)
    ///
    /// Admin should verify username is unique before calling
    /// Future: Add validation/unique constraint
    /// </remarks>
    Task<User> CreateUserAsync(UserDto userDto);

    /// <summary>
    /// Update an existing user account
    /// </summary>
    /// <param name="id">ID of user to update</param>
    /// <param name="userDto">Updated user data</param>
    /// <returns>Updated user</returns>
    /// <exception cref="InvalidOperationException">If user with ID not found</exception>
    /// <remarks>
    /// Can update: Username, Email, FullName, Role, IsActive
    /// Cannot update: Id, CreatedDate, LastLoginDate (system-managed)
    /// </remarks>
    Task<User> UpdateUserAsync(int id, UserDto userDto);

    /// <summary>
    /// Delete a user account (soft delete)
    /// </summary>
    /// <param name="id">ID of user to delete</param>
    /// <returns>Task</returns>
    /// <remarks>
    /// This is a soft delete - sets IsActive to false
    /// User is hidden from lists but data is preserved
    /// Hard delete would remove the user entirely and break task references
    /// </remarks>
    Task DeleteUserAsync(int id);
}
