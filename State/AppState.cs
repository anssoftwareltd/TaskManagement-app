namespace FullstackApp.State;

/// <summary>
/// Global application state management
/// Centralized state with change notification for reactive UI updates
/// Registered as Singleton in DI container for application-wide access
/// </summary>
/// <remarks>
/// Purpose:
/// - Provides shared state across multiple components
/// - Event-driven notifications trigger UI updates
/// - Alternative to cascading parameters for cross-component state
///
/// Current State Properties:
/// - CurrentFilter: Shared search/filter term
/// - IsLoading: Global loading indicator
///
/// Usage Pattern:
/// 1. Inject AppState into component
/// 2. Subscribe to OnChange event in OnInitialized
/// 3. Call StateHasChanged() when event fires
/// 4. Unsubscribe in Dispose() to prevent memory leaks
///
/// Example Component:
/// @code {
///     [Inject] AppState AppState { get; set; }
///
///     protected override void OnInitialized()
///     {
///         AppState.OnChange += StateHasChanged;
///     }
///
///     public void Dispose()
///     {
///         AppState.OnChange -= StateHasChanged;
///     }
/// }
///
/// Singleton Lifetime:
/// - Registered as Singleton in Program.cs
/// - Same instance shared across all components
/// - State persists for entire application session
/// - Cleared only on app reload
///
/// When to use:
/// - State shared across unrelated components
/// - Global UI state (loading indicators, theme, etc.)
/// - Cross-page communication
///
/// When NOT to use:
/// - Component-local state (use @code { private string _value; })
/// - Parent-child communication (use parameters)
/// - Service-level state (keep in services themselves)
/// </remarks>
public class AppState
{
    private string _currentFilter = string.Empty;
    private bool _isLoading = false;

    /// <summary>
    /// Event raised when any state property changes
    /// Components subscribe to this to trigger re-render
    /// </summary>
    /// <remarks>
    /// This is the Observer pattern implementation
    /// Components act as observers of state changes
    /// </remarks>
    public event Action? OnChange;

    /// <summary>
    /// Current filter/search term
    /// Shared across components that need to filter data
    /// </summary>
    /// <remarks>
    /// Example usage:
    /// - User enters search in one component
    /// - Sets AppState.CurrentFilter
    /// - Other components displaying filtered data react to change
    /// - All lists update to show matching items
    ///
    /// Property pattern:
    /// - Setter calls NotifyStateChanged() after value changes
    /// - This triggers OnChange event
    /// - Subscribed components re-render with new filter value
    /// </remarks>
    public string CurrentFilter
    {
        get => _currentFilter;
        set
        {
            // Only notify if value actually changed
            // Prevents unnecessary re-renders
            if (_currentFilter != value)
            {
                _currentFilter = value;
                NotifyStateChanged();
            }
        }
    }

    /// <summary>
    /// Global loading indicator state
    /// Used to show/hide loading spinners during async operations
    /// </summary>
    /// <remarks>
    /// Example usage:
    /// try {
    ///     AppState.IsLoading = true;
    ///     await LoadDataAsync();
    /// } finally {
    ///     AppState.IsLoading = false;
    /// }
    ///
    /// Components can display a loading overlay when IsLoading is true
    /// Useful for showing progress during long-running operations
    /// </remarks>
    public bool IsLoading
    {
        get => _isLoading;
        set
        {
            if (_isLoading != value)
            {
                _isLoading = value;
                NotifyStateChanged();
            }
        }
    }

    /// <summary>
    /// Notify all subscribers that state has changed
    /// Triggers OnChange event which causes components to re-render
    /// </summary>
    /// <remarks>
    /// Called internally by property setters
    /// Can also be called directly if custom notification logic needed
    ///
    /// Thread safety:
    /// - Event invocation is thread-safe (null-conditional operator)
    /// - If no subscribers, invoke does nothing
    /// </remarks>
    private void NotifyStateChanged()
    {
        OnChange?.Invoke();
    }

    // Add more global state properties as needed:
    // - public string CurrentTheme { get; set; }
    // - public bool IsSidebarOpen { get; set; }
    // - public NotificationSettings Notifications { get; set; }
}
