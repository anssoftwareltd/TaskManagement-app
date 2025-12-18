using FullstackApp.Models.Domain;

namespace FullstackApp.Layout;

public partial class MainLayout
{
    // Drawer open/closed state
    // True = open, False = closed
    // On mobile, drawer collapses automatically
    private bool _drawerOpen = true;

    // Current authenticated user
    // Null if no user is logged in
    private User? _currentUser;

    /// <summary>
    /// Component initialization
    /// Subscribes to authentication state changes
    /// Loads current user
    /// </summary>
    /// <remarks>
    /// Lifecycle: Called once when component first renders
    /// Subscribes to AuthState.OnChange to react to login/logout
    /// When user logs in/out, StateHasChanged() is called automatically
    /// </remarks>
    protected override async Task OnInitializedAsync()
    {
        // Subscribe to authentication state changes
        // When user logs in/out, this triggers a re-render
        AuthState.OnChange += StateHasChanged;

        // Load current user for display in header
        _currentUser = await AuthState.GetCurrentUserAsync();
    }

    /// <summary>
    /// Toggle drawer open/closed state
    /// Called when menu button is clicked
    /// </summary>
    /// <remarks>
    /// Useful on mobile to show/hide navigation menu
    /// Desktop typically keeps drawer always open
    /// </remarks>
    private void ToggleDrawer()
    {
        _drawerOpen = !_drawerOpen;
    }

    /// <summary>
    /// Cleanup when component is disposed
    /// Unsubscribes from events to prevent memory leaks
    /// </summary>
    /// <remarks>
    /// IMPORTANT: Always unsubscribe from events in Dispose()
    /// Failure to unsubscribe causes memory leaks
    /// Component stays in memory because event handler holds reference
    ///
    /// Lifecycle: Called when component is removed from UI
    /// In layout components, this is rarely called (layouts persist)
    /// But good practice to implement for completeness
    /// </remarks>
    public void Dispose()
    {
        AuthState.OnChange -= StateHasChanged;
    }
}