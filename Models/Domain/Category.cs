namespace FullstackApp.Models.Domain;

/// <summary>
/// Task categorization model
/// Allows grouping and filtering tasks by type or department
/// Categories are shared across all users and defined by administrators
/// </summary>
public class Category
{
    /// <summary>
    /// Unique identifier for the category
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Category name displayed in UI
    /// Examples: Development, Design, Testing, Documentation
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Hex color code for visual identification
    /// Used in chips and badges throughout the UI
    /// Should be a valid CSS color (e.g., #2196F3)
    /// Default is Material Design Blue
    /// </summary>
    public string Color { get; set; } = "#1976d2";

    /// <summary>
    /// Optional description explaining the category purpose
    /// Helps users understand when to use this category
    /// </summary>
    public string? Description { get; set; }
}
