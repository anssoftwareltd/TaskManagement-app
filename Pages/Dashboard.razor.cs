using FullstackApp.Models.Domain;
using FullstackApp.Models.Domain.Enums;
using MudBlazor;

namespace FullstackApp.Pages;

public partial class Dashboard
{
    private User? _currentUser;
    private List<TaskItem> _recentTasks = new();
    private int _totalTasks;
    private int _inProgressTasks;
    private int _completedTasks;
    private int _overdueTasks;

    /// <summary>
    /// Load dashboard data for current user
    /// </summary>
    protected override async Task OnInitializedAsync()
    {
        _currentUser = await AuthState.GetCurrentUserAsync();

        if (_currentUser != null)
        {
            await LoadDashboardData();
        }
    }

    /// <summary>
    /// Calculate statistics and load recent tasks
    /// </summary>
    /// <remarks>
    /// Loads:
    /// - Tasks created by user
    /// - Tasks assigned to user
    /// - Combines and deduplicates
    ///
    /// Calculates:
    /// - Total task count
    /// - In progress count
    /// - Completed count
    /// - Overdue count (due date passed and not completed)
    /// </remarks>
    private async Task LoadDashboardData()
    {
        // Load all tasks for current user
        var tasks = await TaskService.GetTasksByUserAsync(_currentUser!.Id);
        var assignedTasks = await TaskService.GetTasksAssignedToUserAsync(_currentUser.Id);

        // Combine and remove duplicates
        var allUserTasks = tasks.Union(assignedTasks).Distinct().ToList();

        // Calculate statistics
        _totalTasks = allUserTasks.Count;
        _inProgressTasks = allUserTasks.Count(t => t.Status == Models.Domain.Enums.TaskStatus.InProgress);
        _completedTasks = allUserTasks.Count(t => t.Status == Models.Domain.Enums.TaskStatus.Completed);
        _overdueTasks = allUserTasks.Count(t =>
            t.DueDate.HasValue &&
            t.DueDate.Value < DateTime.Now &&
            t.Status != Models.Domain.Enums.TaskStatus.Completed
        );

        // Get 5 most recent tasks
        _recentTasks = allUserTasks
            .OrderByDescending(t => t.LastModifiedDate)
            .Take(5)
            .ToList();
    }

    /// <summary>
    /// Get color for task status chip
    /// </summary>
    private Color GetStatusColor(Models.Domain.Enums.TaskStatus status) => status switch
    {
        Models.Domain.Enums.TaskStatus.NotStarted => Color.Default,
        Models.Domain.Enums.TaskStatus.InProgress => Color.Warning,
        Models.Domain.Enums.TaskStatus.Completed => Color.Success,
        Models.Domain.Enums.TaskStatus.OnHold => Color.Info,
        Models.Domain.Enums.TaskStatus.Cancelled => Color.Error,
        _ => Color.Default
    };

    /// <summary>
    /// Get color for priority chip
    /// </summary>
    private Color GetPriorityColor(Priority priority) => priority switch
    {
        Priority.Low => Color.Success,
        Priority.Medium => Color.Warning,
        Priority.High => Color.Error,
        _ => Color.Default
    };
}