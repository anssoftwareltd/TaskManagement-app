namespace FullstackApp.Models.DTOs.Api;

/// <summary>
/// Request DTO for creating/updating tasks
/// Matches the API request structure
/// </summary>
public class TaskRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int TypeId { get; set; }
    public int StatusId { get; set; }
    public int PriorityId { get; set; }
    public int? AssignedTo { get; set; }
    public DateTime? DueDate { get; set; }
}
