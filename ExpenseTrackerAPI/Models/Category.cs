namespace ExpenseTrackerAPI.Models;

public class Category
{
    public Guid    Id          { get; set; } = Guid.NewGuid();
    public Guid    UserId      { get; set; }
    public string  Name        { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string  Color       { get; set; } = "#6366F1"; // default indigo
    public string  Icon        { get; set; } = "💰";
    public DateTime CreatedAt  { get; set; } = DateTime.UtcNow;
}
