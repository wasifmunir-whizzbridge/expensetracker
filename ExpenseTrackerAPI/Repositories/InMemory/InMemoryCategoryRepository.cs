using System.Collections.Concurrent;
using ExpenseTrackerAPI.Models;
using ExpenseTrackerAPI.Repositories.Interfaces;

namespace ExpenseTrackerAPI.Repositories.InMemory;

public class InMemoryCategoryRepository : ICategoryRepository
{
    private readonly ConcurrentDictionary<Guid, Category> _store = new();

    public Task<IEnumerable<Category>> GetAllByUserIdAsync(Guid userId)
        => Task.FromResult(_store.Values
            .Where(c => c.UserId == userId)
            .OrderBy(c => c.Name)
            .AsEnumerable());

    public Task<Category?> GetByIdAsync(Guid id, Guid userId)
        => Task.FromResult(_store.TryGetValue(id, out var c) && c.UserId == userId ? c : null);

    public Task<Category> CreateAsync(Category category)
    {
        _store[category.Id] = category;
        return Task.FromResult(category);
    }

    public Task<Category> UpdateAsync(Category category)
    {
        _store[category.Id] = category;
        return Task.FromResult(category);
    }

    public Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        if (_store.TryGetValue(id, out var c) && c.UserId == userId)
            return Task.FromResult(_store.TryRemove(id, out _));
        return Task.FromResult(false);
    }

    public Task<bool> NameExistsForUserAsync(Guid userId, string name)
        => Task.FromResult(_store.Values.Any(c =>
            c.UserId == userId &&
            c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)));
}
