using Microsoft.AspNetCore.Components;

namespace FullstackApp.Components.Shared;

public partial class SearchBar
{
    /// <summary>
    /// Current search term
    /// Two-way bound to parent component
    /// </summary>
    /// <remarks>
    /// Two-way binding pattern:
    /// - SearchTerm property: Current value
    /// - SearchTermChanged event: Notifies parent of changes
    ///
    /// Parent usage:
    /// @bind-SearchTerm="parentSearchVariable"
    /// </remarks>
    [Parameter]
    public string SearchTerm { get; set; } = string.Empty;

    /// <summary>
    /// Event callback for search term changes
    /// Part of two-way binding pattern
    /// </summary>
    [Parameter]
    public EventCallback<string> SearchTermChanged { get; set; }

    /// <summary>
    /// Event callback when search is triggered
    /// Fired when user clicks search icon or presses Enter
    /// </summary>
    /// <remarks>
    /// Parent receives current search term
    /// Parent should execute search with this term
    ///
    /// Example parent code:
    /// private async Task HandleSearch(string searchTerm)
    /// {
    ///     _tasks = await TaskService.SearchTasksAsync(searchTerm);
    /// }
    /// </remarks>
    [Parameter]
    public EventCallback<string> OnSearchTriggered { get; set; }

    /// <summary>
    /// Trigger search operation
    /// Called when search icon clicked or Enter pressed
    /// </summary>
    private async Task OnSearch()
    {
        await OnSearchTriggered.InvokeAsync(SearchTerm);
    }
}