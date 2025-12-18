using FullstackApp.Components.Shared;
using FullstackApp.Models.Domain;
using FullstackApp.Models.Domain.Enums;
using FullstackApp.Resources.Localization;
using MudBlazor;

namespace FullstackApp.Pages.Admin;

public partial class AdminTaskList
{
    private bool _isAdmin;
    private User? _currentUser;
    private List<TaskItem> _tasks = new();
    private List<TaskItem> _filteredTasks = new();
    private string _searchTerm = string.Empty;
    private bool _loading = true;

    protected override async Task OnInitializedAsync()
    {
        _currentUser = await AuthState.GetCurrentUserAsync();
        _isAdmin = await AuthState.IsAdminAsync();

        if (_isAdmin)
        {
            await LoadTasks();
        }
    }

    private async Task LoadTasks()
    {
        _loading = true;
        _tasks = await TaskService.GetAllTasksAsync(); // Admin sees ALL tasks
        _filteredTasks = _tasks;
        _loading = false;
        StateHasChanged();
    }

    private async Task SearchTasks(string searchTerm)
    {
        _loading = true;

        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            await LoadTasks();
        }
        else
        {
            _filteredTasks = await TaskService.SearchTasksAsync(searchTerm, null); // No user filter
        }

        _loading = false;
    }

    private async Task OpenAddTaskDialog()
    {
        var parameters = new DialogParameters
    {
        { "CurrentUserId", _currentUser!.Id }
    };

        var options = new DialogOptions { CloseButton = true, MaxWidth = MaxWidth.Medium, FullWidth = true };
        var dialog = await DialogService.ShowAsync<TaskDialog>(Localization.GetString(ResourceKeys.AddTask), parameters, options);
        var result = await dialog.Result;

        if (!result.Canceled)
        {
            Snackbar.Add(Localization.GetString(ResourceKeys.TaskCreatedSuccess), Severity.Success);
            await LoadTasks();
        }
    }

    private async Task OpenEditTaskDialog(TaskItem task)
    {
        var parameters = new DialogParameters
    {
        { "Task", task },
        { "CurrentUserId", _currentUser!.Id }
    };

        var options = new DialogOptions { CloseButton = true, MaxWidth = MaxWidth.Medium, FullWidth = true };
        var dialog = await DialogService.ShowAsync<TaskDialog>(Localization.GetString(ResourceKeys.EditTask), parameters, options);
        var result = await dialog.Result;

        if (!result.Canceled)
        {
            Snackbar.Add(Localization.GetString(ResourceKeys.TaskUpdatedSuccess), Severity.Success);
            await LoadTasks();
        }
    }

    private async Task DeleteTask(TaskItem task)
    {
        var parameters = new DialogParameters
    {
        { "ContentText", $"{Localization.GetString(ResourceKeys.ConfirmDelete)} '{task.Title}'?" }
    };

        var dialog = await DialogService.ShowAsync<ConfirmDialog>(Localization.GetString(ResourceKeys.DeleteTask), parameters);
        var result = await dialog.Result;

        if (!result.Canceled)
        {
            try
            {
                await TaskService.DeleteTaskAsync(task.Id);

                // Remove from local lists immediately for responsive UI
                _tasks.RemoveAll(t => t.Id == task.Id);
                _filteredTasks.RemoveAll(t => t.Id == task.Id);

                Snackbar.Add(Localization.GetString(ResourceKeys.TaskDeletedSuccess), Severity.Success);
                StateHasChanged();

                // Reload to ensure consistency with backend
                await LoadTasks();
            }
            catch (Exception ex)
            {
                Snackbar.Add($"Error deleting task: {ex.Message}", Severity.Error);
            }
        }
    }

    private Color GetStatusColor(Models.Domain.Enums.TaskStatus status) => status switch
    {
        Models.Domain.Enums.TaskStatus.NotStarted => Color.Default,
        Models.Domain.Enums.TaskStatus.InProgress => Color.Warning,
        Models.Domain.Enums.TaskStatus.Completed => Color.Success,
        Models.Domain.Enums.TaskStatus.OnHold => Color.Info,
        Models.Domain.Enums.TaskStatus.Cancelled => Color.Error,
        _ => Color.Default
    };

    private Color GetPriorityColor(Priority priority) => priority switch
    {
        Priority.Low => Color.Success,
        Priority.Medium => Color.Warning,
        Priority.High => Color.Error,
        _ => Color.Default
    };
}