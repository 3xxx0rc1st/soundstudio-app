using SoundStudioApi.Models;

namespace SoundStudioApi.DTOs;

public class UserDto
{
    public int Id { get; set; }
    public string Fullname { get; set; } = null!;
    public string Email { get; set; } = null!;
    public int RoleId { get; set; }
    public string RoleName { get; set; } = null!;  
}

public class CreateUserDto
{
    public string Fullname { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
    public int RoleId { get; set; }
}

public class UpdateUserDto
{
    public string? Fullname { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
    public int? RoleId { get; set; }
}

// Для логина
public class LoginDto
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}

public class LoginResponseDto
{
    public string Token { get; set; } = null!;
    public int UserId { get; set; }
    public string Fullname { get; set; } = null!;
    public string RoleName { get; set; } = null!;  
}
