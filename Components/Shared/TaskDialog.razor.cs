using FullstackApp.Models.Domain;
using FullstackApp.Models.Domain.Enums;
using FullstackApp.Models.DTOs;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace FullstackApp.Components.Shared;

public partial class TaskDialog
{
    [CascadingParameter]
    IMudDialogInstance MudDialog { get; set; } = null!;

    /// <summary>
    /// Task to edit (null for new task)
    /// Passed when opening dialog
    /// </summary>
    [Parameter]
    public TaskItem? Task { get; set; }

    /// <summary>
    /// ID of user creating the task
    /// Used for new tasks (CreatedByUserId)
    /// </summary>
    [Parameter]
    public int CurrentUserId { get; set; }

    private MudForm _form = null!;
    private bool _isValid;
    private TaskDto _taskDto = new();
    private DateTime? _dueDate;
    private List<Category> _categories = new();
    private List<User> _users = new();

    /// <summary>
    /// Load categories and users for dropdowns
    /// Populate form if editing existing task
    /// </summary>
    protected override async Task OnInitializedAsync()
    {
        // Load reference data for dropdowns
        _categories = await TaskService.GetCategoriesAsync();
        _users = await UserService.GetAllUsersAsync();

        if (Task != null)
        {
            // Editing existing task - populate form
            _taskDto = new TaskDto
            {
                Id = Task.Id,
                Title = Task.Title,
                Description = Task.Description,
                Priority = Task.Priority,
                Status = Task.Status,
                CategoryId = Task.CategoryId,
                AssignedToUserId = Task.AssignedToUserId,
                DueDate = Task.DueDate
            };
            _dueDate = Task.DueDate;
        }
        else
        {
            // New task - set defaults
            _taskDto.Priority = Priority.Medium;
            _taskDto.Status = Models.Domain.Enums.TaskStatus.NotStarted;
            _taskDto.CategoryId = _categories.FirstOrDefault()?.Id ?? 1;
        }
    }

    /// <summary>
    /// Save task (create or update)
    /// Validates form and calls appropriate service method
    /// </summary>
    private async Task Save()
    {
        // Validate form
        await _form.Validate();
        if (!_isValid) return;

        // Update due date from picker
        _taskDto.DueDate = _dueDate;

        TaskItem result;
        if (Task != null)
        {
            // Update existing task
            result = await TaskService.UpdateTaskAsync(Task.Id, _taskDto);
        }
        else
        {
            // Create new task
            result = await TaskService.CreateTaskAsync(_taskDto, CurrentUserId);
        }

        // Close dialog with success result
        MudDialog.Close(DialogResult.Ok(result));
    }

    private void Cancel() => MudDialog.Cancel();
}