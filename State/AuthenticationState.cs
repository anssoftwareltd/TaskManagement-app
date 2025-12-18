using FullstackApp.Models.Domain;
using FullstackApp.Models.Domain.Enums;
using FullstackApp.Services.Interfaces;

namespace FullstackApp.State;

/// <summary>
/// Authentication state wrapper
/// Provides reactive authentication state management for UI components
/// Wraps IAuthenticationService and propagates state change events
/// Registered as Scoped in DI container (effectively singleton in Blazor WASM)
/// </summary>
/// <remarks>
/// Purpose:
/// - Simplifies authentication state access in components
/// - Provides change notifications when auth state changes
/// - Centralizes common auth checks (IsAuthenticated, IsAdmin)
///
/// Why both IAuthenticationService and AuthenticationState?
/// - IAuthenticationService: Core auth logic (login, logout, role checks)
/// - AuthenticationState: UI-friendly wrapper with reactive events
/// - Separation of concerns: Service handles logic, State handles UI notifications
///
/// Usage in Components:
/// @code {
///     [Inject] AuthenticationState AuthState { get; set; }
///
///     protected override async Task OnInitializedAsync()
///     {
///         AuthState.OnChange += StateHasChanged;
///         var user = await AuthState.GetCurrentUserAsync();
///     }
///
///     public void Dispose()
///     {
///         AuthState.OnChange -= StateHasChanged;
///     }
/// }
///
/// Event Flow:
/// 1. User logs in via IAuthenticationService.LoginAsync()
/// 2. Service raises AuthenticationStateChanged event
/// 3. AuthenticationState catches event and raises own OnChange
/// 4. Components subscribed to OnChange re-render
/// 5. UI updates to show user-specific content
///
/// Common Scenarios:
/// - NavMenu subscribes to show/hide admin links
/// - MainLayout subscribes to display user name in header
/// - Pages subscribe to redirect if not authenticated
/// </remarks>
public class AuthenticationState
{
    private readonly IAuthenticationService _authService;

    /// <summary>
    /// Event raised when authentication state changes (login/logout)
    /// Components subscribe to trigger re-renders
    /// </summary>
    public event Action? OnChange;

    /// <summary>
    /// Constructor with dependency injection
    /// Subscribes to authentication service events
    /// </summary>
    /// <param name="authService">Authentication service to wrap</param>
    /// <remarks>
    /// Subscribes to _authService.AuthenticationStateChanged
    /// When service raises event, this class raises its own OnChange event
    /// This creates a chain of notifications from service to UI
    /// </remarks>
    public AuthenticationState(IAuthenticationService authService)
    {
        _authService = authService;

        // Subscribe to service events and propagate to UI components
        // When user logs in/out, service raises event, we catch and notify UI
        _authService.AuthenticationStateChanged += (s, e) => NotifyStateChanged();
    }

    /// <summary>
    /// Get the currently authenticated user
    /// </summary>
    /// <returns>Current user or null if not authenticated</returns>
    /// <remarks>
    /// Delegates to underlying authentication service
    /// Provides convenient access for components
    ///
    /// Example usage:
    /// var user = await AuthState.GetCurrentUserAsync();
    /// if (user == null)
    /// {
    ///     NavigationManager.NavigateTo("/login");
    /// }
    /// </remarks>
    public async Task<User?> GetCurrentUserAsync()
    {
        return await _authService.GetCurrentUserAsync();
    }

    /// <summary>
    /// Check if any user is currently authenticated
    /// </summary>
    /// <returns>True if user is logged in, false otherwise</returns>
    /// <remarks>
    /// Convenience method - simpler than checking GetCurrentUserAsync() != null
    ///
    /// Example usage:
    /// @if (await AuthState.IsAuthenticatedAsync())
    /// {
    ///     <p>Welcome back!</p>
    /// }
    /// else
    /// {
    ///     <p>Please <a href="/login">login</a></p>
    /// }
    /// </remarks>
    public async Task<bool> IsAuthenticatedAsync()
    {
        var user = await GetCurrentUserAsync();
        return user != null;
    }

    /// <summary>
    /// Check if current user is an administrator
    /// </summary>
    /// <returns>True if user has Administrator role, false otherwise</returns>
    /// <remarks>
    /// Convenience method for common role check
    /// Delegates to service's IsInRoleAsync method
    ///
    /// Example usage:
    /// @if (await AuthState.IsAdminAsync())
    /// {
    ///     <MudNavGroup Title="Administration">
    ///         <MudNavLink Href="/admin/users">User Management</MudNavLink>
    ///     </MudNavGroup>
    /// }
    ///
    /// Returns false if no user is logged in
    /// Ensures secure default (deny access if not authenticated)
    /// </remarks>
    public async Task<bool> IsAdminAsync()
    {
        return await _authService.IsInRoleAsync(UserRole.Administrator);
    }

    /// <summary>
    /// Notify subscribers that authentication state has changed
    /// Triggers component re-renders
    /// </summary>
    /// <remarks>
    /// Called when IAuthenticationService raises AuthenticationStateChanged
    /// Propagates event to subscribed components
    ///
    /// Event chain:
    /// 1. User calls authService.LoginAsync()
    /// 2. Service completes login
    /// 3. Service raises AuthenticationStateChanged
    /// 4. This method catches event
    /// 5. Invokes OnChange to notify components
    /// 6. Components call StateHasChanged()
    /// 7. UI re-renders with new auth state
    /// </remarks>
    private void NotifyStateChanged()
    {
        OnChange?.Invoke();
    }

    // Additional helper methods can be added:
    // - public async Task<bool> IsInRoleAsync(UserRole role)
    // - public async Task<string> GetUserNameAsync()
    // - public async Task<int?> GetUserIdAsync()
}
