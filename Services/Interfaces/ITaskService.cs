using FullstackApp.Models.Domain;
using FullstackApp.Models.DTOs;

namespace FullstackApp.Services.Interfaces;

/// <summary>
/// Task management operations interface
/// Business logic layer for task-related functionality
/// Same interface works for both JSON storage and REST API backend
/// </summary>
/// <remarks>
/// This service handles:
/// - Task CRUD operations
/// - User-specific task filtering
/// - Search and query functionality
/// - Navigation property population (Category, User relationships)
///
/// All methods are async to support both current JSON loading and future API calls
/// </remarks>
public interface ITaskService
{
    /// <summary>
    /// Get all tasks in the system
    /// Admin-only operation - regular users should use GetTasksByUserAsync
    /// </summary>
    /// <returns>All tasks ordered by creation date (most recent first)</returns>
    Task<List<TaskItem>> GetAllTasksAsync();

    /// <summary>
    /// Get tasks created by a specific user
    /// Returns tasks where CreatedByUserId matches the provided userId
    /// </summary>
    /// <param name="userId">ID of the user who created the tasks</param>
    /// <returns>Tasks created by the user, ordered by creation date</returns>
    Task<List<TaskItem>> GetTasksByUserAsync(int userId);

    /// <summary>
    /// Get tasks assigned to a specific user
    /// Returns tasks where AssignedToUserId matches the provided userId
    /// </summary>
    /// <param name="userId">ID of the assigned user</param>
    /// <returns>Tasks assigned to the user, ordered by creation date</returns>
    Task<List<TaskItem>> GetTasksAssignedToUserAsync(int userId);

    /// <summary>
    /// Search for tasks by keyword
    /// Searches across: Title, Description, Category Name, Status, Priority
    /// Case-insensitive search
    /// </summary>
    /// <param name="searchTerm">Keyword to search for</param>
    /// <param name="userId">Optional user ID to filter results (null for admin view)</param>
    /// <returns>Matching tasks ordered by creation date</returns>
    /// <remarks>
    /// If userId is provided, only returns tasks created by or assigned to that user
    /// If userId is null (admin), searches all tasks
    /// </remarks>
    Task<List<TaskItem>> SearchTasksAsync(string searchTerm, int? userId = null);

    /// <summary>
    /// Get a single task by ID
    /// </summary>
    /// <param name="id">Task ID</param>
    /// <returns>Task with matching ID, or null if not found</returns>
    Task<TaskItem?> GetTaskByIdAsync(int id);

    /// <summary>
    /// Create a new task
    /// </summary>
    /// <param name="taskDto">Task data from user input</param>
    /// <param name="createdByUserId">ID of user creating the task</param>
    /// <returns>Newly created task with generated ID and timestamps</returns>
    /// <remarks>
    /// Automatically sets:
    /// - New ID (auto-incremented)
    /// - CreatedDate (current time)
    /// - LastModifiedDate (current time)
    /// - CreatedByUserId (from parameter)
    /// </remarks>
    Task<TaskItem> CreateTaskAsync(TaskDto taskDto, int createdByUserId);

    /// <summary>
    /// Update an existing task
    /// </summary>
    /// <param name="id">ID of task to update</param>
    /// <param name="taskDto">Updated task data</param>
    /// <returns>Updated task</returns>
    /// <exception cref="InvalidOperationException">If task with ID not found</exception>
    /// <remarks>
    /// Automatically updates LastModifiedDate
    /// If Status changes to Completed, sets CompletedDate
    /// </remarks>
    Task<TaskItem> UpdateTaskAsync(int id, TaskDto taskDto);

    /// <summary>
    /// Delete a task
    /// </summary>
    /// <param name="id">ID of task to delete</param>
    /// <returns>Task</returns>
    /// <remarks>
    /// Hard delete - task is permanently removed
    /// Consider implementing soft delete for production (IsDeleted flag)
    /// </remarks>
    Task DeleteTaskAsync(int id);

    /// <summary>
    /// Get all available categories
    /// Used for dropdown lists in task creation/editing
    /// </summary>
    /// <returns>All categories</returns>
    Task<List<Category>> GetCategoriesAsync();
}
