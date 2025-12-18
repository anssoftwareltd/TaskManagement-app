namespace FullstackApp.Layout;

public partial class NavMenu
{
    // Track if user is authenticated
    private bool _isAuthenticated;

    // Track if user is administrator
    private bool _isAdmin;

    /// <summary>
    /// Component initialization
    /// Checks authentication status and role
    /// Subscribes to authentication state changes
    /// </summary>
    /// <remarks>
    /// Lifecycle: Called when component first renders
    ///
    /// Authentication State Changes:
    /// When user logs in/out, AuthState.OnChange event fires
    /// This causes StateHasChanged() which re-renders the menu
    /// Menu items update dynamically based on new auth state
    ///
    /// Example flow:
    /// 1. User not logged in -> Shows Dashboard and Login link
    /// 2. User logs in as regular user -> Shows Dashboard and My Tasks
    /// 3. User switches to admin -> Shows Dashboard, My Tasks, and Admin section
    /// </remarks>
    protected override async Task OnInitializedAsync()
    {
        // Subscribe to authentication changes
        // When user logs in/out, menu will refresh
        AuthState.OnChange += OnAuthStateChanged;

        // Load initial authentication state
        await LoadAuthenticationStateAsync();
    }

    /// <summary>
    /// Load current authentication state
    /// Sets _isAuthenticated and _isAdmin flags
    /// </summary>
    /// <remarks>
    /// Called:
    /// - On component initialization
    /// - When authentication state changes (login/logout)
    ///
    /// These flags control menu visibility:
    /// - _isAuthenticated: Show "My Tasks" link
    /// - _isAdmin: Show "Administration" group
    /// </remarks>
    private async Task LoadAuthenticationStateAsync()
    {
        _isAuthenticated = await AuthState.IsAuthenticatedAsync();
        _isAdmin = await AuthState.IsAdminAsync();
    }

    /// <summary>
    /// Event handler for authentication state changes
    /// Reloads auth state and triggers re-render
    /// </summary>
    /// <remarks>
    /// Called when:
    /// - User logs in
    /// - User logs out
    /// - User switches accounts
    ///
    /// Process:
    /// 1. Reload authentication state (async)
    /// 2. Call StateHasChanged() to re-render menu
    /// 3. Menu items update based on new _isAuthenticated and _isAdmin values
    ///
    /// Async void is acceptable here because:
    /// - Event handlers can't be async Task
    /// - We don't need to await the result
    /// - Exceptions are caught by Blazor error boundary
    /// </remarks>
    private async void OnAuthStateChanged()
    {
        await LoadAuthenticationStateAsync();
        StateHasChanged();
    }

    /// <summary>
    /// Cleanup when component is disposed
    /// Unsubscribes from authentication events
    /// </summary>
    /// <remarks>
    /// CRITICAL: Prevents memory leaks
    ///
    /// Without unsubscribe:
    /// - AuthState keeps reference to this component
    /// - Component can't be garbage collected
    /// - Memory leak accumulates over time
    ///
    /// With unsubscribe:
    /// - Reference is removed
    /// - Component can be garbage collected
    /// - Memory is freed properly
    ///
    /// NavMenu is in MainLayout which persists, so dispose rarely called
    /// But still good practice for defensive programming
    /// </remarks>
    public void Dispose()
    {
        AuthState.OnChange -= OnAuthStateChanged;
    }
}