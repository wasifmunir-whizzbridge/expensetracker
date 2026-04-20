namespace ExpenseTrackerAPI.Models;

public class Expense
{
    public Guid     Id          { get; set; } = Guid.NewGuid();
    public Guid     UserId      { get; set; }
    public Guid     CategoryId  { get; set; }
    public string   Title       { get; set; } = string.Empty;
    public string?  Description { get; set; }
    public decimal  Amount      { get; set; }
    public string   Currency    { get; set; } = "USD";
    public DateTime Date        { get; set; } = DateTime.UtcNow;
    public DateTime CreatedAt   { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt   { get; set; } = DateTime.UtcNow;
}
