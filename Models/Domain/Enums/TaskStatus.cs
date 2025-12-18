namespace FullstackApp.Models.Domain.Enums;

/// <summary>
/// Task lifecycle states
/// Enables filtering and workflow management
/// Represents the current state of a task from creation to completion
/// </summary>
public enum TaskStatus
{
    /// <summary>
    /// Task has been created but work has not started yet
    /// </summary>
    NotStarted = 0,

    /// <summary>
    /// Task is currently being worked on
    /// </summary>
    InProgress = 1,

    /// <summary>
    /// Task has been finished successfully
    /// CompletedDate should be set when task reaches this state
    /// </summary>
    Completed = 2,

    /// <summary>
    /// Task is temporarily paused or blocked
    /// Waiting for external dependencies or resources
    /// </summary>
    OnHold = 3,

    /// <summary>
    /// Task has been cancelled and will not be completed
    /// Task is no longer relevant or required
    /// </summary>
    Cancelled = 4
}
