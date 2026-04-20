using ExpenseTrackerAPI.Models;

namespace ExpenseTrackerAPI.Repositories.Interfaces;

public interface IUserRepository
{
    Task<User?>         GetByIdAsync(Guid id);
    Task<User?>         GetByEmailAsync(string email);
    Task<User?>         GetByUsernameAsync(string username);
    Task<User>          CreateAsync(User user);
    Task<bool>          EmailExistsAsync(string email);
    Task<bool>          UsernameExistsAsync(string username);
}

public interface IExpenseRepository
{
    Task<IEnumerable<Models.Expense>> GetAllByUserIdAsync(Guid userId);
    Task<Models.Expense?>             GetByIdAsync(Guid id, Guid userId);
    Task<Models.Expense>              CreateAsync(Models.Expense expense);
    Task<Models.Expense>              UpdateAsync(Models.Expense expense);
    Task<bool>                        DeleteAsync(Guid id, Guid userId);
    Task<IEnumerable<Models.Expense>> GetByDateRangeAsync(Guid userId, DateTime from, DateTime to);
    Task<IEnumerable<Models.Expense>> GetByCategoryAsync(Guid userId, Guid categoryId);
}

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetAllByUserIdAsync(Guid userId);
    Task<Category?>             GetByIdAsync(Guid id, Guid userId);
    Task<Category>              CreateAsync(Category category);
    Task<Category>              UpdateAsync(Category category);
    Task<bool>                  DeleteAsync(Guid id, Guid userId);
    Task<bool>                  NameExistsForUserAsync(Guid userId, string name);
}
