using ExpenseTrackerAPI.DTOs.Expense;
using ExpenseTrackerAPI.Models;
using ExpenseTrackerAPI.Repositories.Interfaces;
using ExpenseTrackerAPI.Services.Interfaces;

namespace ExpenseTrackerAPI.Services;

public class ExpenseService : IExpenseService
{
    private readonly IExpenseRepository  _expenses;
    private readonly ICategoryRepository _categories;

    public ExpenseService(IExpenseRepository expenses, ICategoryRepository categories)
    {
        _expenses   = expenses;
        _categories = categories;
    }

    public async Task<IEnumerable<ExpenseResponse>> GetAllAsync(Guid userId)
    {
        var expenses = await _expenses.GetAllByUserIdAsync(userId);
        return await MapManyAsync(expenses, userId);
    }

    public async Task<ExpenseResponse> GetByIdAsync(Guid id, Guid userId)
    {
        var expense = await _expenses.GetByIdAsync(id, userId)
            ?? throw new KeyNotFoundException("Expense not found.");
        return await MapOneAsync(expense, userId);
    }

    public async Task<ExpenseResponse> CreateAsync(CreateExpenseRequest request, Guid userId)
    {
        var category = await _categories.GetByIdAsync(request.CategoryId, userId)
            ?? throw new KeyNotFoundException("Category not found.");

        var expense = new Expense
        {
            UserId      = userId,
            CategoryId  = request.CategoryId,
            Title       = request.Title.Trim(),
            Description = request.Description?.Trim(),
            Amount      = request.Amount,
            Currency    = request.Currency.ToUpperInvariant(),
            Date        = request.Date?.ToUniversalTime() ?? DateTime.UtcNow
        };

        await _expenses.CreateAsync(expense);
        return MapToResponse(expense, category.Name);
    }

    public async Task<ExpenseResponse> UpdateAsync(Guid id, UpdateExpenseRequest request, Guid userId)
    {
        var expense = await _expenses.GetByIdAsync(id, userId)
            ?? throw new KeyNotFoundException("Expense not found.");

        if (request.CategoryId.HasValue)
        {
            var cat = await _categories.GetByIdAsync(request.CategoryId.Value, userId)
                ?? throw new KeyNotFoundException("Category not found.");
            expense.CategoryId = request.CategoryId.Value;
        }

        if (request.Title       is not null) expense.Title       = request.Title.Trim();
        if (request.Description is not null) expense.Description = request.Description.Trim();
        if (request.Amount.HasValue)         expense.Amount      = request.Amount.Value;
        if (request.Currency    is not null) expense.Currency    = request.Currency.ToUpperInvariant();
        if (request.Date.HasValue)           expense.Date        = request.Date.Value.ToUniversalTime();

        await _expenses.UpdateAsync(expense);
        var category = await _categories.GetByIdAsync(expense.CategoryId, userId);
        return MapToResponse(expense, category?.Name ?? "Unknown");
    }

    public async Task DeleteAsync(Guid id, Guid userId)
    {
        var deleted = await _expenses.DeleteAsync(id, userId);
        if (!deleted) throw new KeyNotFoundException("Expense not found.");
    }

    public async Task<ExpenseSummaryResponse> GetSummaryAsync(Guid userId, DateTime? from, DateTime? to)
    {
        IEnumerable<Expense> expenses;

        if (from.HasValue && to.HasValue)
            expenses = await _expenses.GetByDateRangeAsync(userId, from.Value, to.Value);
        else
            expenses = await _expenses.GetAllByUserIdAsync(userId);

        var list = expenses.ToList();

        var byCategory = new List<CategoryBreakdown>();
        foreach (var group in list.GroupBy(e => e.CategoryId))
        {
            var cat = await _categories.GetByIdAsync(group.Key, userId);
            byCategory.Add(new CategoryBreakdown
            {
                CategoryName = cat?.Name ?? "Unknown",
                TotalAmount  = group.Sum(e => e.Amount),
                Count        = group.Count()
            });
        }

        return new ExpenseSummaryResponse
        {
            TotalAmount  = list.Sum(e => e.Amount),
            TotalCount   = list.Count,
            Currency     = list.FirstOrDefault()?.Currency ?? "USD",
            ByCategory   = byCategory.OrderByDescending(b => b.TotalAmount).ToList()
        };
    }

    private async Task<IEnumerable<ExpenseResponse>> MapManyAsync(IEnumerable<Expense> expenses, Guid userId)
    {
        var result = new List<ExpenseResponse>();
        foreach (var e in expenses)
            result.Add(await MapOneAsync(e, userId));
        return result;
    }

    private async Task<ExpenseResponse> MapOneAsync(Expense e, Guid userId)
    {
        var cat = await _categories.GetByIdAsync(e.CategoryId, userId);
        return MapToResponse(e, cat?.Name ?? "Unknown");
    }

    private static ExpenseResponse MapToResponse(Expense e, string categoryName) => new()
    {
        Id           = e.Id,
        Title        = e.Title,
        Description  = e.Description,
        Amount       = e.Amount,
        Currency     = e.Currency,
        CategoryId   = e.CategoryId,
        CategoryName = categoryName,
        Date         = e.Date,
        CreatedAt    = e.CreatedAt,
        UpdatedAt    = e.UpdatedAt
    };
}
