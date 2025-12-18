using FullstackApp.Models.Domain.Enums;

namespace FullstackApp.Models.Domain;

/// <summary>
/// Core task entity representing a work item
/// Contains all task properties and relationships to users and categories
/// Supports full lifecycle from creation to completion
/// </summary>
public class TaskItem
{
    /// <summary>
    /// Unique identifier for the task
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Task title - brief description of what needs to be done
    /// Required field, displayed prominently in task lists
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Detailed description of the task
    /// Optional - provides additional context and requirements
    /// Supports multi-line text
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Task priority level (Low, Medium, High)
    /// Used for sorting and filtering
    /// Helps users focus on important work first
    /// </summary>
    public Priority Priority { get; set; }

    /// <summary>
    /// Current status of the task (NotStarted, InProgress, Completed, OnHold, Cancelled)
    /// Tracks task through its workflow lifecycle
    /// When set to Completed, CompletedDate should be set automatically
    /// </summary>
    public Models.Domain.Enums.TaskStatus Status { get; set; }

    /// <summary>
    /// Foreign key to Category table
    /// Every task must belong to a category for organization
    /// </summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// Foreign key to User who created the task
    /// Required - every task has an owner
    /// Creator can always edit/delete their tasks
    /// </summary>
    public int CreatedByUserId { get; set; }

    /// <summary>
    /// Foreign key to User who is assigned to work on the task
    /// Optional - tasks can be unassigned
    /// Assigned users can view and edit these tasks
    /// </summary>
    public int? AssignedToUserId { get; set; }

    /// <summary>
    /// When the task was created
    /// Set automatically on creation, never changes
    /// Used for sorting and auditing
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// When the task should be completed by
    /// Optional - not all tasks have deadlines
    /// Tasks past due date (and not completed) should be highlighted
    /// </summary>
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// When the task was actually completed
    /// Nullable - only set when Status changes to Completed
    /// Used for reporting and metrics
    /// </summary>
    public DateTime? CompletedDate { get; set; }

    /// <summary>
    /// Last time any task property was modified
    /// Updated whenever task is edited
    /// Used for sorting by recent activity
    /// </summary>
    public DateTime LastModifiedDate { get; set; }

    // ==================== Navigation Properties ====================
    // These are not stored in JSON - populated by service layer
    // Provides object graph for easy access to related data

    /// <summary>
    /// Navigation property to Category
    /// Populated by TaskService when loading tasks
    /// Allows access to category details without separate lookup
    /// </summary>
    public Category? Category { get; set; }

    /// <summary>
    /// Navigation property to User who created the task
    /// Populated by TaskService when loading tasks
    /// Allows displaying creator name without separate query
    /// </summary>
    public User? CreatedBy { get; set; }

    /// <summary>
    /// Navigation property to User assigned to the task
    /// Populated by TaskService when loading tasks
    /// Null if task is unassigned
    /// </summary>
    public User? AssignedTo { get; set; }
}
