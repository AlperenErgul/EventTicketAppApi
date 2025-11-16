namespace Application.DTOs.Auth;

public class RegisterUserRequest
{
    public string Email { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string Password { get; set; } = null!;
}