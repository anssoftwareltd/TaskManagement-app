using FullstackApp.Models.Domain.Enums;

namespace FullstackApp.Models.DTOs;

/// <summary>
/// Data Transfer Object for task creation and updates
/// Separates API contracts from domain models
/// Contains only the properties that can be set/modified by users
/// </summary>
/// <remarks>
/// This DTO excludes auto-generated fields like Id, CreatedDate, CreatedByUserId
/// which are set by the service layer, not by user input.
/// When migrating to REST API, this exact structure can be used for API requests.
/// </remarks>
public class TaskDto
{
    /// <summary>
    /// Task ID - only populated for update operations
    /// Null when creating a new task
    /// </summary>
    public int? Id { get; set; }

    /// <summary>
    /// Task title
    /// Required field - cannot be empty
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Detailed task description
    /// Optional - can be null or empty
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Task priority level
    /// Required - defaults to Medium in UI if not specified
    /// </summary>
    public Priority Priority { get; set; }

    /// <summary>
    /// Current task status
    /// Required - defaults to NotStarted for new tasks
    /// </summary>
    public Models.Domain.Enums.TaskStatus Status { get; set; }

    /// <summary>
    /// Category ID for task classification
    /// Required - every task must belong to a category
    /// </summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// User ID to assign the task to
    /// Optional - can be null for unassigned tasks
    /// </summary>
    public int? AssignedToUserId { get; set; }

    /// <summary>
    /// Task deadline
    /// Optional - not all tasks have due dates
    /// </summary>
    public DateTime? DueDate { get; set; }
}
