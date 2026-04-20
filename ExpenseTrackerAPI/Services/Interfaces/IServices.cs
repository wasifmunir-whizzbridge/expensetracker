using ExpenseTrackerAPI.DTOs.Auth;
using ExpenseTrackerAPI.DTOs.Category;
using ExpenseTrackerAPI.DTOs.Expense;

namespace ExpenseTrackerAPI.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponse>  RegisterAsync(RegisterRequest request);
    Task<AuthResponse>  LoginAsync(LoginRequest request);
}

public interface IExpenseService
{
    Task<IEnumerable<ExpenseResponse>> GetAllAsync(Guid userId);
    Task<ExpenseResponse>              GetByIdAsync(Guid id, Guid userId);
    Task<ExpenseResponse>              CreateAsync(CreateExpenseRequest request, Guid userId);
    Task<ExpenseResponse>              UpdateAsync(Guid id, UpdateExpenseRequest request, Guid userId);
    Task                               DeleteAsync(Guid id, Guid userId);
    Task<ExpenseSummaryResponse>       GetSummaryAsync(Guid userId, DateTime? from, DateTime? to);
}

public interface ICategoryService
{
    Task<IEnumerable<CategoryResponse>> GetAllAsync(Guid userId);
    Task<CategoryResponse>              GetByIdAsync(Guid id, Guid userId);
    Task<CategoryResponse>              CreateAsync(CreateCategoryRequest request, Guid userId);
    Task<CategoryResponse>              UpdateAsync(Guid id, UpdateCategoryRequest request, Guid userId);
    Task                                DeleteAsync(Guid id, Guid userId);
}
