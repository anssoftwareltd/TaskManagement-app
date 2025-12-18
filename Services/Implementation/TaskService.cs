using FullstackApp.Models.Domain;
using FullstackApp.Models.DTOs;
using FullstackApp.Services.Interfaces;

namespace FullstackApp.Services.Implementation;

/// <summary>
/// Task management service implementation
/// Handles task CRUD operations with navigation property population
/// Implements business logic for task filtering, searching, and workflow
/// </summary>
/// <remarks>
/// Key Features:
/// - Lazy loading with in-memory caching
/// - Navigation property population (mimics Entity Framework behavior)
/// - User-specific filtering for security
/// - Multi-field search functionality
/// - Automatic timestamp management
///
/// Navigation Properties:
/// Tasks have relationships to Categories and Users
/// Service populates these relationships from separate collections
/// This mimics SQL JOIN operations that would happen in API backend
///
/// Example:
/// TaskItem has CategoryId = 1
/// Service finds Category with Id = 1
/// Sets TaskItem.Category to that Category object
/// UI can then display task.Category.Name without separate lookup
/// </remarks>
public class TaskService : ITaskService
{
    private readonly IDataService _dataService;
    private readonly IUserService _userService;
    private List<TaskItem> _tasks = new();
    private List<Category> _categories = new();

    /// <summary>
    /// Constructor with dependency injection
    /// </summary>
    /// <param name="dataService">Data access for loading JSON files</param>
    /// <param name="userService">User service for populating user navigation properties</param>
    public TaskService(IDataService dataService, IUserService userService)
    {
        _dataService = dataService;
        _userService = userService;
    }

    /// <summary>
    /// Ensure tasks and categories data is loaded
    /// Lazy loading pattern - loads once and caches in memory
    /// </summary>
    /// <remarks>
    /// Load sequence:
    /// 1. Load tasks from tasks.json
    /// 2. Load categories from categories.json
    /// 3. Populate navigation properties (Category, CreatedBy, AssignedTo)
    ///
    /// Performance:
    /// - Only loads on first access
    /// - All subsequent operations use cached data
    /// - Navigation properties populated once after loading
    /// </remarks>
    private async Task EnsureDataLoadedAsync()
    {
        if (!_tasks.Any())
        {
            // Load tasks and categories from JSON
            _tasks = await _dataService.LoadDataAsync<TaskItem>("tasks.json");
            _categories = await _dataService.LoadDataAsync<Category>("categories.json");

            // Populate navigation properties
            // This creates the object relationships similar to Entity Framework includes
            await PopulateNavigationPropertiesAsync();
        }
    }

    /// <summary>
    /// Populate navigation properties for all tasks
    /// Simulates SQL JOIN operations by linking related objects
    /// </summary>
    /// <remarks>
    /// For each task:
    /// 1. Find matching Category by CategoryId
    /// 2. Find CreatedBy User by CreatedByUserId
    /// 3. Find AssignedTo User by AssignedToUserId (if assigned)
    ///
    /// This allows UI to access related data directly:
    /// - task.Category.Name instead of looking up category separately
    /// - task.CreatedBy.FullName instead of looking up user
    /// - task.AssignedTo.FullName (null if unassigned)
    ///
    /// In a real API with Entity Framework:
    /// This would be done server-side with Include():
    /// dbContext.Tasks
    ///   .Include(t => t.Category)
    ///   .Include(t => t.CreatedBy)
    ///   .Include(t => t.AssignedTo)
    /// </remarks>
    private async Task PopulateNavigationPropertiesAsync()
    {
        // Get all users for relationship lookup
        var users = await _userService.GetAllUsersAsync();

        foreach (var task in _tasks)
        {
            // Populate Category navigation property
            task.Category = _categories.FirstOrDefault(c => c.Id == task.CategoryId);

            // Populate CreatedBy User navigation property
            task.CreatedBy = users.FirstOrDefault(u => u.Id == task.CreatedByUserId);

            // Populate AssignedTo User navigation property (may be null)
            task.AssignedTo = task.AssignedToUserId.HasValue
                ? users.FirstOrDefault(u => u.Id == task.AssignedToUserId.Value)
                : null;
        }
    }

    /// <summary>
    /// Get all tasks (admin-only operation)
    /// </summary>
    public async Task<List<TaskItem>> GetAllTasksAsync()
    {
        await EnsureDataLoadedAsync();

        // Return all tasks ordered by most recent first
        return _tasks.OrderByDescending(t => t.CreatedDate).ToList();
    }

    /// <summary>
    /// Get tasks created by a specific user
    /// </summary>
    public async Task<List<TaskItem>> GetTasksByUserAsync(int userId)
    {
        await EnsureDataLoadedAsync();

        // Filter by creator, ordered by most recent
        return _tasks
            .Where(t => t.CreatedByUserId == userId)
            .OrderByDescending(t => t.CreatedDate)
            .ToList();
    }

    /// <summary>
    /// Get tasks assigned to a specific user
    /// </summary>
    public async Task<List<TaskItem>> GetTasksAssignedToUserAsync(int userId)
    {
        await EnsureDataLoadedAsync();

        // Filter by assigned user, ordered by most recent
        return _tasks
            .Where(t => t.AssignedToUserId == userId)
            .OrderByDescending(t => t.CreatedDate)
            .ToList();
    }

    /// <summary>
    /// Search tasks by keyword across multiple fields
    /// </summary>
    /// <param name="searchTerm">Search keyword (case-insensitive)</param>
    /// <param name="userId">Optional user filter (null for admin search)</param>
    /// <remarks>
    /// Search fields:
    /// - Title (partial match)
    /// - Description (partial match)
    /// - Category Name (partial match)
    /// - Status (enum value as string)
    /// - Priority (enum value as string)
    ///
    /// Security:
    /// - If userId provided: Only searches user's own tasks + assigned tasks
    /// - If userId null: Searches all tasks (admin)
    ///
    /// Example searches:
    /// - "design" -> Finds tasks in Design category, or with "design" in title
    /// - "high" -> Finds tasks with High priority
    /// - "progress" -> Finds tasks with InProgress status
    /// </remarks>
    public async Task<List<TaskItem>> SearchTasksAsync(string searchTerm, int? userId = null)
    {
        await EnsureDataLoadedAsync();

        var query = _tasks.AsEnumerable();

        // Apply user filter for security (regular users see only their tasks)
        if (userId.HasValue)
        {
            query = query.Where(t =>
                t.CreatedByUserId == userId.Value ||
                t.AssignedToUserId == userId.Value);
        }

        // Apply search filter if term provided
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            // Convert to lowercase for case-insensitive comparison
            searchTerm = searchTerm.ToLower();

            query = query.Where(t =>
                // Search in title
                (t.Title?.ToLower().Contains(searchTerm) ?? false) ||
                // Search in description
                (t.Description?.ToLower().Contains(searchTerm) ?? false) ||
                // Search in category name
                (t.Category?.Name?.ToLower().Contains(searchTerm) ?? false) ||
                // Search in status (e.g., "progress" matches "InProgress")
                t.Status.ToString().ToLower().Contains(searchTerm) ||
                // Search in priority (e.g., "high" matches "High")
                t.Priority.ToString().ToLower().Contains(searchTerm)
            );
        }

        // Return results ordered by most recent
        return query.OrderByDescending(t => t.CreatedDate).ToList();
    }

    /// <summary>
    /// Get a single task by ID
    /// </summary>
    public async Task<TaskItem?> GetTaskByIdAsync(int id)
    {
        await EnsureDataLoadedAsync();

        return _tasks.FirstOrDefault(t => t.Id == id);
    }

    /// <summary>
    /// Create a new task
    /// </summary>
    /// <param name="taskDto">Task data from user input</param>
    /// <param name="createdByUserId">ID of user creating the task</param>
    /// <remarks>
    /// Auto-generates:
    /// - Id: Max existing ID + 1 (or 1 if no tasks)
    /// - CreatedDate: Current timestamp
    /// - LastModifiedDate: Current timestamp
    /// - CreatedByUserId: From parameter (current logged-in user)
    ///
    /// From DTO:
    /// - Title, Description, Priority, Status, CategoryId
    /// - AssignedToUserId (optional)
    /// - DueDate (optional)
    ///
    /// After creation:
    /// - Populates navigation properties for the new task
    /// - Attempts to save to JSON (no-op in current implementation)
    /// </remarks>
    public async Task<TaskItem> CreateTaskAsync(TaskDto taskDto, int createdByUserId)
    {
        await EnsureDataLoadedAsync();

        // Generate new ID
        var newId = _tasks.Any() ? _tasks.Max(t => t.Id) + 1 : 1;

        // Create new task from DTO
        var task = new TaskItem
        {
            Id = newId,
            Title = taskDto.Title,
            Description = taskDto.Description,
            Priority = taskDto.Priority,
            Status = taskDto.Status,
            CategoryId = taskDto.CategoryId,
            CreatedByUserId = createdByUserId,
            AssignedToUserId = taskDto.AssignedToUserId,
            DueDate = taskDto.DueDate,
            CreatedDate = DateTime.Now,
            LastModifiedDate = DateTime.Now,
            CompletedDate = null // Will be set when status changes to Completed
        };

        // Add to in-memory list
        _tasks.Add(task);

        // Populate navigation properties for the new task
        await PopulateNavigationPropertiesAsync();

        // Attempt to save (no-op in WebAssembly)
        await _dataService.SaveDataAsync("tasks.json", _tasks);

        return task;
    }

    /// <summary>
    /// Update an existing task
    /// </summary>
    /// <exception cref="InvalidOperationException">If task not found</exception>
    /// <remarks>
    /// Updates all properties from DTO
    /// Auto-updates LastModifiedDate
    ///
    /// Special logic:
    /// - If status changes to Completed and CompletedDate is null
    ///   -> Sets CompletedDate to now
    /// - This allows tracking when tasks were actually finished
    ///
    /// Preserves:
    /// - Id, CreatedDate, CreatedByUserId (immutable)
    /// </remarks>
    public async Task<TaskItem> UpdateTaskAsync(int id, TaskDto taskDto)
    {
        await EnsureDataLoadedAsync();

        // Find task to update
        var task = await GetTaskByIdAsync(id);
        if (task == null)
        {
            throw new InvalidOperationException($"Task with ID {id} not found");
        }

        // Update properties from DTO
        task.Title = taskDto.Title;
        task.Description = taskDto.Description;
        task.Priority = taskDto.Priority;
        task.Status = taskDto.Status;
        task.CategoryId = taskDto.CategoryId;
        task.AssignedToUserId = taskDto.AssignedToUserId;
        task.DueDate = taskDto.DueDate;
        task.LastModifiedDate = DateTime.Now;

        // Auto-set CompletedDate when status changes to Completed
        if (task.Status == Models.Domain.Enums.TaskStatus.Completed && task.CompletedDate == null)
        {
            task.CompletedDate = DateTime.Now;
        }

        // Refresh navigation properties in case relationships changed
        await PopulateNavigationPropertiesAsync();

        // Attempt to save
        await _dataService.SaveDataAsync("tasks.json", _tasks);

        return task;
    }

    /// <summary>
    /// Delete a task (hard delete)
    /// </summary>
    /// <remarks>
    /// Hard Delete:
    /// - Removes task completely from list
    /// - No soft delete / IsDeleted flag
    ///
    /// For production, consider:
    /// - Soft delete approach (add IsDeleted flag)
    /// - Archive instead of delete
    /// - Prevent deletion of completed tasks
    /// </remarks>
    public async Task DeleteTaskAsync(int id)
    {
        await EnsureDataLoadedAsync();

        var task = await GetTaskByIdAsync(id);
        if (task != null)
        {
            // Remove from in-memory list
            _tasks.Remove(task);

            // Attempt to save
            await _dataService.SaveDataAsync("tasks.json", _tasks);
        }
    }

    /// <summary>
    /// Get all categories for dropdown lists
    /// </summary>
    public async Task<List<Category>> GetCategoriesAsync()
    {
        await EnsureDataLoadedAsync();

        return _categories;
    }
}
