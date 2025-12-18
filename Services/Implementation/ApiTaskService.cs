using System.Net.Http.Json;
using System.Web;
using FullstackApp.Models.Domain;
using FullstackApp.Models.Domain.Enums;
using FullstackApp.Models.DTOs;
using FullstackApp.Models.DTOs.Api;
using FullstackApp.Services.Interfaces;

namespace FullstackApp.Services.Implementation;

/// <summary>
/// API-based task service
/// Communicates with backend API for task management operations
/// </summary>
public class ApiTaskService : ITaskService
{
    private readonly HttpClient _httpClient;

    public ApiTaskService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<TaskItem>> GetAllTasksAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/Task");

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                throw new UnauthorizedAccessException("Please login to view tasks");
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                throw new UnauthorizedAccessException("You don't have permission to view these tasks");
            }

            response.EnsureSuccessStatusCode();

            var apiTasks = await response.Content.ReadFromJsonAsync<List<TaskResponse>>();
            return apiTasks?.Select(MapToTaskItem).ToList() ?? new List<TaskItem>();
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Failed to load tasks: {ex.Message}");
            return new List<TaskItem>();
        }
    }

    public async Task<List<TaskItem>> GetTasksByUserAsync(int userId)
    {
        // Get all tasks and filter by created by user
        var allTasks = await GetAllTasksAsync();
        return allTasks.Where(t => t.CreatedByUserId == userId).ToList();
    }

    public async Task<List<TaskItem>> GetTasksAssignedToUserAsync(int userId)
    {
        // Get all tasks and filter by assigned to user
        var allTasks = await GetAllTasksAsync();
        return allTasks.Where(t => t.AssignedToUserId == userId).ToList();
    }

    public async Task<List<TaskItem>> SearchTasksAsync(string searchTerm, int? userId = null)
    {
        try
        {
            var query = HttpUtility.ParseQueryString(string.Empty);
            query["search"] = searchTerm;

            var response = await _httpClient.GetAsync($"api/Tasks?{query}");

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                throw new UnauthorizedAccessException("Please login to search tasks");
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                throw new UnauthorizedAccessException("You don't have permission to search tasks");
            }

            response.EnsureSuccessStatusCode();

            var apiTasks = await response.Content.ReadFromJsonAsync<List<TaskResponse>>();
            var tasks = apiTasks?.Select(MapToTaskItem).ToList() ?? new List<TaskItem>();

            // Additional client-side filtering if userId is provided
            if (userId.HasValue)
            {
                tasks = tasks.Where(t => t.CreatedByUserId == userId.Value || t.AssignedToUserId == userId.Value).ToList();
            }

            return tasks;
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Failed to search tasks: {ex.Message}");
            return new List<TaskItem>();
        }
    }

    public async Task<TaskItem?> GetTaskByIdAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/Tasks/{id}");

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                throw new UnauthorizedAccessException("Please login to view this task");
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                throw new UnauthorizedAccessException("You don't have permission to view this task");
            }

            response.EnsureSuccessStatusCode();

            var apiTask = await response.Content.ReadFromJsonAsync<TaskResponse>();
            return apiTask != null ? MapToTaskItem(apiTask) : null;
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Failed to load task {id}: {ex.Message}");
            return null;
        }
    }

    public async Task<TaskItem> CreateTaskAsync(TaskDto taskDto, int createdByUserId)
    {
        try
        {
            var request = new TaskRequest
            {
                Name = taskDto.Title,
                Description = taskDto.Description,
                TypeId = taskDto.CategoryId, // Assuming TypeId maps to CategoryId
                StatusId = (int)taskDto.Status + 1, // Convert enum to API status ID (1-based)
                PriorityId = (int)taskDto.Priority + 1, // Convert enum to API priority ID (1-based)
                AssignedTo = taskDto.AssignedToUserId,
                DueDate = taskDto.DueDate
            };

            var response = await _httpClient.PostAsJsonAsync("api/Tasks", request);

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                throw new UnauthorizedAccessException("Please login to create tasks");
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                throw new UnauthorizedAccessException("You don't have permission to create tasks");
            }

            response.EnsureSuccessStatusCode();

            var apiTask = await response.Content.ReadFromJsonAsync<TaskResponse>();
            if (apiTask == null)
            {
                throw new InvalidOperationException("Failed to create task");
            }

            return MapToTaskItem(apiTask);
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Failed to create task: {ex.Message}");
            throw new InvalidOperationException("Failed to create task. Please try again.");
        }
    }

    public async Task<TaskItem> UpdateTaskAsync(int id, TaskDto taskDto)
    {
        try
        {
            var request = new TaskRequest
            {
                Name = taskDto.Title,
                Description = taskDto.Description,
                TypeId = taskDto.CategoryId,
                StatusId = (int)taskDto.Status + 1,
                PriorityId = (int)taskDto.Priority + 1,
                AssignedTo = taskDto.AssignedToUserId,
                DueDate = taskDto.DueDate
            };

            var response = await _httpClient.PutAsJsonAsync($"api/Tasks/{id}", request);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                throw new InvalidOperationException("Task not found");
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                throw new UnauthorizedAccessException("Please login to update tasks");
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                throw new UnauthorizedAccessException("You don't have permission to update this task");
            }

            response.EnsureSuccessStatusCode();

            // Fetch the updated task
            var updatedTask = await GetTaskByIdAsync(id);
            if (updatedTask == null)
            {
                throw new InvalidOperationException($"Task with ID {id} not found after update");
            }

            return updatedTask;
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Failed to update task {id}: {ex.Message}");
            throw new InvalidOperationException("Failed to update task. Please try again.");
        }
    }

    public async Task DeleteTaskAsync(int id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"api/Tasks/{id}");

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                throw new InvalidOperationException("Task not found");
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                throw new UnauthorizedAccessException("Please login to delete tasks");
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                throw new UnauthorizedAccessException("You don't have permission to delete this task");
            }

            response.EnsureSuccessStatusCode();
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Failed to delete task {id}: {ex.Message}");
            throw new InvalidOperationException("Failed to delete task. Please try again.");
        }
    }

    public async Task<List<Category>> GetCategoriesAsync()
    {
        // For now, return a default list of categories
        // In a real implementation, this would call an API endpoint
        return new List<Category>
        {
            new Category { Id = 1, Name = "Work" },
            new Category { Id = 2, Name = "Personal" },
            new Category { Id = 3, Name = "Shopping" },
            new Category { Id = 4, Name = "Health" },
            new Category { Id = 5, Name = "Other" }
        };
    }

    private TaskItem MapToTaskItem(TaskResponse apiTask)
    {
        return new TaskItem
        {
            Id = apiTask.Id,
            Title = apiTask.Name,
            Description = apiTask.Description,
            Priority = MapPriority(apiTask.PriorityId),
            Status = MapStatus(apiTask.StatusId),
            CategoryId = apiTask.TypeId,
            AssignedToUserId = apiTask.AssignedTo,
            DueDate = apiTask.DueDate,
            CreatedByUserId = apiTask.CreatedBy,
            CreatedDate = apiTask.CreatedOn ?? DateTime.Now,
            LastModifiedDate = apiTask.ModifiedOn ?? DateTime.Now,
            CompletedDate = apiTask.CompletedDate,
            // Populate navigation properties with basic information
            Category = new Category
            {
                Id = apiTask.TypeId,
                Name = apiTask.TypeName
            },
            CreatedBy = !string.IsNullOrEmpty(apiTask.CreatedByName) ? new User
            {
                Id = apiTask.CreatedBy,
                FullName = apiTask.CreatedByName
            } : null,
            AssignedTo = apiTask.AssignedTo.HasValue && !string.IsNullOrEmpty(apiTask.AssignedToName) ? new User
            {
                Id = apiTask.AssignedTo.Value,
                FullName = apiTask.AssignedToName
            } : null
        };
    }

    private Priority MapPriority(int priorityId)
    {
        return priorityId switch
        {
            1 => Priority.Low,
            2 => Priority.Medium,
            3 => Priority.High,
            _ => Priority.Medium
        };
    }

    private Models.Domain.Enums.TaskStatus MapStatus(int statusId)
    {
        return statusId switch
        {
            1 => Models.Domain.Enums.TaskStatus.NotStarted,
            2 => Models.Domain.Enums.TaskStatus.InProgress,
            3 => Models.Domain.Enums.TaskStatus.Completed,
            4 => Models.Domain.Enums.TaskStatus.OnHold,
            5 => Models.Domain.Enums.TaskStatus.Cancelled,
            _ => Models.Domain.Enums.TaskStatus.NotStarted
        };
    }
}
