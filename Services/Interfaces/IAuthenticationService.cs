using FullstackApp.Models.Domain;
using FullstackApp.Models.Domain.Enums;
using FullstackApp.Models.DTOs.Api;

namespace FullstackApp.Services.Interfaces;

/// <summary>
/// Authentication service interface
/// Manages user authentication and authorization state
/// Supports both mock authentication and real API authentication with JWT tokens
/// </summary>
public interface IAuthenticationService
{
    /// <summary>
    /// Get the currently authenticated user
    /// </summary>
    /// <returns>Current user object, or null if not authenticated</returns>
    Task<User?> GetCurrentUserAsync();

    /// <summary>
    /// Authenticate a user with email and password (API implementation)
    /// </summary>
    /// <param name="email">User email</param>
    /// <param name="password">User password</param>
    /// <returns>Tuple with success status and message</returns>
    Task<(bool Success, string Message)> LoginAsync(string email, string password);

    /// <summary>
    /// Register a new user (API implementation)
    /// </summary>
    /// <param name="request">Registration request data</param>
    /// <returns>Tuple with success status and message</returns>
    Task<(bool Success, string Message)> RegisterAsync(RegisterRequest request);

    /// <summary>
    /// Initialize authentication state from stored token
    /// </summary>
    Task InitializeAsync();

    /// <summary>
    /// Authenticate a user (mock - no password required)
    /// Used by MockAuthService only
    /// </summary>
    /// <param name="userId">ID of user to login as</param>
    Task LoginAsync(int userId);

    /// <summary>
    /// Log out the current user
    /// </summary>
    Task LogoutAsync();

    /// <summary>
    /// Check if current user has a specific role
    /// </summary>
    /// <param name="role">Role to check for</param>
    /// <returns>True if current user has the specified role</returns>
    Task<bool> IsInRoleAsync(UserRole role);

    /// <summary>
    /// Event raised when authentication state changes
    /// Fired on login, logout, or role changes
    /// </summary>
    event EventHandler? AuthenticationStateChanged;
}
