using System.Collections.Concurrent;
using ExpenseTrackerAPI.Models;
using ExpenseTrackerAPI.Repositories.Interfaces;

namespace ExpenseTrackerAPI.Repositories.InMemory;

public class InMemoryExpenseRepository : IExpenseRepository
{
    private readonly ConcurrentDictionary<Guid, Expense> _store = new();

    public Task<IEnumerable<Expense>> GetAllByUserIdAsync(Guid userId)
        => Task.FromResult(_store.Values
            .Where(e => e.UserId == userId)
            .OrderByDescending(e => e.Date)
            .AsEnumerable());

    public Task<Expense?> GetByIdAsync(Guid id, Guid userId)
        => Task.FromResult(_store.TryGetValue(id, out var e) && e.UserId == userId ? e : null);

    public Task<Expense> CreateAsync(Expense expense)
    {
        _store[expense.Id] = expense;
        return Task.FromResult(expense);
    }

    public Task<Expense> UpdateAsync(Expense expense)
    {
        expense.UpdatedAt = DateTime.UtcNow;
        _store[expense.Id] = expense;
        return Task.FromResult(expense);
    }

    public Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        if (_store.TryGetValue(id, out var e) && e.UserId == userId)
            return Task.FromResult(_store.TryRemove(id, out _));
        return Task.FromResult(false);
    }

    public Task<IEnumerable<Expense>> GetByDateRangeAsync(Guid userId, DateTime from, DateTime to)
        => Task.FromResult(_store.Values
            .Where(e => e.UserId == userId && e.Date >= from && e.Date <= to)
            .OrderByDescending(e => e.Date)
            .AsEnumerable());

    public Task<IEnumerable<Expense>> GetByCategoryAsync(Guid userId, Guid categoryId)
        => Task.FromResult(_store.Values
            .Where(e => e.UserId == userId && e.CategoryId == categoryId)
            .OrderByDescending(e => e.Date)
            .AsEnumerable());
}
