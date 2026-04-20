using ExpenseTrackerAPI.DTOs.Category;
using ExpenseTrackerAPI.Models;
using ExpenseTrackerAPI.Repositories.Interfaces;
using ExpenseTrackerAPI.Services.Interfaces;

namespace ExpenseTrackerAPI.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categories;
    private readonly IExpenseRepository  _expenses;

    public CategoryService(ICategoryRepository categories, IExpenseRepository expenses)
    {
        _categories = categories;
        _expenses   = expenses;
    }

    public async Task<IEnumerable<CategoryResponse>> GetAllAsync(Guid userId)
    {
        var cats     = await _categories.GetAllByUserIdAsync(userId);
        var expenses = await _expenses.GetAllByUserIdAsync(userId);
        return cats.Select(c => MapToResponse(c, expenses.Count(e => e.CategoryId == c.Id)));
    }

    public async Task<CategoryResponse> GetByIdAsync(Guid id, Guid userId)
    {
        var cat = await _categories.GetByIdAsync(id, userId)
            ?? throw new KeyNotFoundException("Category not found.");
        var count = (await _expenses.GetByCategoryAsync(userId, id)).Count();
        return MapToResponse(cat, count);
    }

    public async Task<CategoryResponse> CreateAsync(CreateCategoryRequest request, Guid userId)
    {
        if (await _categories.NameExistsForUserAsync(userId, request.Name))
            throw new InvalidOperationException($"Category '{request.Name}' already exists.");

        var category = new Category
        {
            UserId      = userId,
            Name        = request.Name.Trim(),
            Description = request.Description?.Trim(),
            Color       = request.Color,
            Icon        = request.Icon
        };

        await _categories.CreateAsync(category);
        return MapToResponse(category, 0);
    }

    public async Task<CategoryResponse> UpdateAsync(Guid id, UpdateCategoryRequest request, Guid userId)
    {
        var cat = await _categories.GetByIdAsync(id, userId)
            ?? throw new KeyNotFoundException("Category not found.");

        if (request.Name is not null)
        {
            if (await _categories.NameExistsForUserAsync(userId, request.Name) &&
                !cat.Name.Equals(request.Name, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException($"Category '{request.Name}' already exists.");
            cat.Name = request.Name.Trim();
        }

        if (request.Description is not null) cat.Description = request.Description.Trim();
        if (request.Color       is not null) cat.Color       = request.Color;
        if (request.Icon        is not null) cat.Icon        = request.Icon;

        await _categories.UpdateAsync(cat);
        var count = (await _expenses.GetByCategoryAsync(userId, id)).Count();
        return MapToResponse(cat, count);
    }

    public async Task DeleteAsync(Guid id, Guid userId)
    {
        var exists = await _categories.GetByIdAsync(id, userId)
            ?? throw new KeyNotFoundException("Category not found.");

        var usedByExpenses = (await _expenses.GetByCategoryAsync(userId, id)).Any();
        if (usedByExpenses)
            throw new InvalidOperationException("Cannot delete a category that has associated expenses.");

        await _categories.DeleteAsync(id, userId);
    }

    private static CategoryResponse MapToResponse(Category c, int expenseCount) => new()
    {
        Id           = c.Id,
        Name         = c.Name,
        Description  = c.Description,
        Color        = c.Color,
        Icon         = c.Icon,
        ExpenseCount = expenseCount,
        CreatedAt    = c.CreatedAt
    };
}
