namespace FullstackApp.Models.Domain.Enums;

/// <summary>
/// Priority levels for tasks
/// Used for sorting and filtering tasks by importance
/// Values are ordered from least to most important for easy comparison
/// </summary>
public enum Priority
{
    /// <summary>
    /// Low priority task - can be done when time permits
    /// </summary>
    Low = 0,

    /// <summary>
    /// Medium priority task - normal importance
    /// </summary>
    Medium = 1,

    /// <summary>
    /// High priority task - requires immediate attention
    /// </summary>
    High = 2
}
