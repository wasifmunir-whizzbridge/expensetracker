using System.Collections.Concurrent;
using ExpenseTrackerAPI.Models;
using ExpenseTrackerAPI.Repositories.Interfaces;

namespace ExpenseTrackerAPI.Repositories.InMemory;

/// <summary>
/// Thread-safe in-memory user store.
/// Replace with an EF Core / SQL implementation in production.
/// </summary>
public class InMemoryUserRepository : IUserRepository
{
    private readonly ConcurrentDictionary<Guid, User> _store = new();

    public Task<User?> GetByIdAsync(Guid id)
        => Task.FromResult(_store.TryGetValue(id, out var user) ? user : null);

    public Task<User?> GetByEmailAsync(string email)
        => Task.FromResult(_store.Values.FirstOrDefault(u =>
            u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)));

    public Task<User?> GetByUsernameAsync(string username)
        => Task.FromResult(_store.Values.FirstOrDefault(u =>
            u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)));

    public Task<User> CreateAsync(User user)
    {
        _store[user.Id] = user;
        return Task.FromResult(user);
    }

    public Task<bool> EmailExistsAsync(string email)
        => Task.FromResult(_store.Values.Any(u =>
            u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)));

    public Task<bool> UsernameExistsAsync(string username)
        => Task.FromResult(_store.Values.Any(u =>
            u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)));
}
