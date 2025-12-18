using FullstackApp.Models.Domain;
using FullstackApp.Models.Domain.Enums;
using FullstackApp.Models.DTOs.Api;
using FullstackApp.Services.Interfaces;

namespace FullstackApp.Services.Implementation;

/// <summary>
/// Mock authentication service for testing and demonstration
/// Allows switching between user accounts without passwords
/// Perfect for testing role-based access control features
/// </summary>
/// <remarks>
/// Current Implementation (Mock):
/// - No password validation
/// - Users can freely switch between any account
/// - User selection done via dropdown on login page
/// - Great for testing different user perspectives quickly
///
/// Future Implementation (Real with API):
/// - LoginAsync(username, password) validates credentials against backend
/// - Returns JWT token on successful authentication
/// - Stores token in browser (localStorage or sessionStorage)
/// - Includes token in Authorization header for API requests
/// - Implements token refresh logic
/// - Handles token expiration
///
/// Event-Driven State:
/// - Raises AuthenticationStateChanged event on login/logout
/// - UI components subscribe to react to auth changes
/// - Example: NavMenu shows/hides admin links based on role
/// </remarks>
public class MockAuthService : IAuthenticationService
{
    private readonly IUserService _userService;
    private User? _currentUser;

    /// <summary>
    /// Event raised when authentication state changes (login/logout)
    /// Components should subscribe to this to refresh UI
    /// </summary>
    public event EventHandler? AuthenticationStateChanged;

    /// <summary>
    /// Constructor with dependency injection
    /// </summary>
    /// <param name="userService">User service for loading user details</param>
    public MockAuthService(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Get the currently authenticated user
    /// </summary>
    /// <returns>Current user or null if not logged in</returns>
    /// <remarks>
    /// Used throughout the app to:
    /// - Display current user name in header
    /// - Filter tasks by user
    /// - Check permissions
    /// - Audit task creation/modification
    /// </remarks>
    public async Task<User?> GetCurrentUserAsync()
    {
        return await Task.FromResult(_currentUser);
    }

    /// <summary>
    /// Login as a specific user (mock - no password required)
    /// </summary>
    /// <param name="userId">ID of user to login as</param>
    /// <remarks>
    /// Current (Mock) Flow:
    /// 1. Load user from UserService by ID
    /// 2. Set as current user
    /// 3. Update LastLoginDate
    /// 4. Raise AuthenticationStateChanged event
    ///
    /// Future (Real) Flow:
    /// 1. Send username/password to API: POST /api/auth/login
    /// 2. Receive JWT token and user details
    /// 3. Store token in browser localStorage
    /// 4. Set current user from response
    /// 5. Raise AuthenticationStateChanged event
    ///
    /// Example migration:
    /// var response = await httpClient.PostAsJsonAsync("api/auth/login",
    ///     new { username, password });
    /// var authResult = await response.Content.ReadFromJsonAsync&lt;AuthResult&gt;();
    /// await localStorage.SetItemAsync("authToken", authResult.Token);
    /// _currentUser = authResult.User;
    /// </remarks>
    public async Task LoginAsync(int userId)
    {
        // Load user from service
        _currentUser = await _userService.GetUserByIdAsync(userId);

        if (_currentUser != null)
        {
            // Update last login timestamp
            // Note: This won't persist in current implementation
            // but demonstrates the pattern
            _currentUser.LastLoginDate = DateTime.Now;

            // Notify subscribers that authentication state has changed
            // This triggers UI components to refresh and show user-specific content
            AuthenticationStateChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>
    /// Logout the current user
    /// </summary>
    /// <remarks>
    /// Current (Mock) Flow:
    /// 1. Clear current user
    /// 2. Raise AuthenticationStateChanged event
    ///
    /// Future (Real) Flow:
    /// 1. Call API to invalidate token: POST /api/auth/logout
    /// 2. Remove token from localStorage
    /// 3. Clear current user
    /// 4. Raise AuthenticationStateChanged event
    ///
    /// Example migration:
    /// await httpClient.PostAsync("api/auth/logout", null);
    /// await localStorage.RemoveItemAsync("authToken");
    /// _currentUser = null;
    /// </remarks>
    public async Task LogoutAsync()
    {
        _currentUser = null;

        // Notify subscribers of logout
        AuthenticationStateChanged?.Invoke(this, EventArgs.Empty);

        await Task.CompletedTask;
    }

    /// <summary>
    /// Check if current user has a specific role
    /// </summary>
    /// <param name="role">Role to check for</param>
    /// <returns>True if user has the role, false otherwise</returns>
    /// <remarks>
    /// Used for authorization checks:
    /// - Show/hide admin menu items
    /// - Restrict access to admin pages
    /// - Control which tasks user can see/edit
    ///
    /// Example usage in component:
    /// @code {
    ///     var isAdmin = await AuthService.IsInRoleAsync(UserRole.Administrator);
    ///     if (!isAdmin) {
    ///         // Redirect or show access denied
    ///     }
    /// }
    ///
    /// Returns false if no user is logged in
    /// This ensures unauthorized access is denied by default
    /// </remarks>
    public async Task<bool> IsInRoleAsync(UserRole role)
    {
        var user = await GetCurrentUserAsync();

        // Return true only if user exists AND has the specified role
        return user?.Role == role;
    }

    /// <summary>
    /// Login with email and password
    /// Not supported in mock implementation
    /// </summary>
    public Task<(bool Success, string Message)> LoginAsync(string email, string password)
    {
        throw new NotSupportedException("Mock authentication does not support email/password login");
    }

    /// <summary>
    /// Register a new user
    /// Not supported in mock implementation
    /// </summary>
    public Task<(bool Success, string Message)> RegisterAsync(RegisterRequest request)
    {
        throw new NotSupportedException("Mock authentication does not support registration");
    }

    /// <summary>
    /// Initialize authentication state
    /// Not needed in mock implementation
    /// </summary>
    public Task InitializeAsync()
    {
        return Task.CompletedTask;
    }
}
