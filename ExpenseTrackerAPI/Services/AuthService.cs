using ExpenseTrackerAPI.DTOs.Auth;
using ExpenseTrackerAPI.Helpers;
using ExpenseTrackerAPI.Models;
using ExpenseTrackerAPI.Repositories.Interfaces;
using ExpenseTrackerAPI.Services.Interfaces;

namespace ExpenseTrackerAPI.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IConfiguration  _config;

    public AuthService(IUserRepository users, IConfiguration config)
    {
        _users  = users;
        _config = config;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        if (await _users.EmailExistsAsync(request.Email))
            throw new InvalidOperationException("A user with this email already exists.");

        if (await _users.UsernameExistsAsync(request.Username))
            throw new InvalidOperationException("This username is already taken.");

        var user = new User
        {
            Username     = request.Username.Trim(),
            Email        = request.Email.Trim().ToLowerInvariant(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            FirstName    = request.FirstName.Trim(),
            LastName     = request.LastName.Trim()
        };

        await _users.CreateAsync(user);
        return BuildAuthResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _users.GetByEmailAsync(request.Email.Trim().ToLowerInvariant())
            ?? throw new UnauthorizedAccessException("Invalid email or password.");

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password.");

        return BuildAuthResponse(user);
    }

    private AuthResponse BuildAuthResponse(User user)
    {
        var expiryMins = int.Parse(_config["JwtSettings:ExpiryInMinutes"]!);
        return new AuthResponse
        {
            Token     = JwtHelper.GenerateToken(user, _config),
            ExpiresIn = expiryMins * 60,
            User = new UserDto
            {
                Id        = user.Id,
                Username  = user.Username,
                Email     = user.Email,
                FirstName = user.FirstName,
                LastName  = user.LastName
            }
        };
    }
}
