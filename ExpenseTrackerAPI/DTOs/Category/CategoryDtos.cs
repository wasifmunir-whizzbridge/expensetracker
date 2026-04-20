using System.ComponentModel.DataAnnotations;

namespace ExpenseTrackerAPI.DTOs.Category;

public class CreateCategoryRequest
{
    [Required, MaxLength(100)]
    public string Name        { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    [MaxLength(7)]
    public string Color       { get; set; } = "#6366F1";

    [MaxLength(10)]
    public string Icon        { get; set; } = "💰";
}

public class UpdateCategoryRequest
{
    [MaxLength(100)]
    public string? Name        { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [MaxLength(7)]
    public string? Color       { get; set; }

    [MaxLength(10)]
    public string? Icon        { get; set; }
}

public class CategoryResponse
{
    public Guid    Id           { get; set; }
    public string  Name         { get; set; } = string.Empty;
    public string? Description  { get; set; }
    public string  Color        { get; set; } = string.Empty;
    public string  Icon         { get; set; } = string.Empty;
    public int     ExpenseCount { get; set; }
    public DateTime CreatedAt   { get; set; }
}
