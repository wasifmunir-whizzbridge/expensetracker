using System.ComponentModel.DataAnnotations;

namespace ExpenseTrackerAPI.DTOs.Expense;

public class CreateExpenseRequest
{
    [Required, MaxLength(200)]
    public string Title       { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    [Required, Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
    public decimal Amount      { get; set; }

    [MaxLength(3)]
    public string Currency     { get; set; } = "USD";

    [Required]
    public Guid CategoryId     { get; set; }

    public DateTime? Date      { get; set; }
}

public class UpdateExpenseRequest
{
    [MaxLength(200)]
    public string? Title       { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
    public decimal? Amount     { get; set; }

    [MaxLength(3)]
    public string? Currency    { get; set; }

    public Guid? CategoryId    { get; set; }
    public DateTime? Date      { get; set; }
}

public class ExpenseResponse
{
    public Guid     Id           { get; set; }
    public string   Title        { get; set; } = string.Empty;
    public string?  Description  { get; set; }
    public decimal  Amount       { get; set; }
    public string   Currency     { get; set; } = string.Empty;
    public Guid     CategoryId   { get; set; }
    public string   CategoryName { get; set; } = string.Empty;
    public DateTime Date         { get; set; }
    public DateTime CreatedAt    { get; set; }
    public DateTime UpdatedAt    { get; set; }
}

public class ExpenseSummaryResponse
{
    public decimal TotalAmount        { get; set; }
    public int     TotalCount         { get; set; }
    public string  Currency           { get; set; } = "USD";
    public List<CategoryBreakdown> ByCategory { get; set; } = new();
}

public class CategoryBreakdown
{
    public string  CategoryName { get; set; } = string.Empty;
    public decimal TotalAmount  { get; set; }
    public int     Count        { get; set; }
}
