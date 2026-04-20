using System.ComponentModel.DataAnnotations;

namespace ExpenseTrackerAPI.DTOs.Auth;

public class RegisterRequest
{
    [Required, MinLength(3), MaxLength(50)]
    public string Username  { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email     { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string Password  { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string LastName  { get; set; } = string.Empty;
}

public class LoginRequest
{
    [Required, EmailAddress]
    public string Email    { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public class AuthResponse
{
    public string Token     { get; set; } = string.Empty;
    public string TokenType { get; set; } = "Bearer";
    public int    ExpiresIn { get; set; }   // seconds
    public UserDto User     { get; set; } = null!;
}

public class UserDto
{
    public Guid   Id        { get; set; }
    public string Username  { get; set; } = string.Empty;
    public string Email     { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName  { get; set; } = string.Empty;
}
