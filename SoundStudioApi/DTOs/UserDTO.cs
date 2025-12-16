using SoundStudioApi.Models;

namespace SoundStudioApi.DTOs;

public class UserDto
{
    public int Id { get; set; }
    public string Fullname { get; set; } = null!;
    public string Email { get; set; } = null!;
    public Role Role { get; set; }
}
