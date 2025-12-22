using Microsoft.EntityFrameworkCore;
using SoundStudioApi.Data;
using SoundStudioApi.DTOs;
using SoundStudioApi.Models;
using BCrypt.Net;

namespace SoundStudioApi.Services;

public class UserService(SoundStudioContext context) : IUserService
{
    private readonly SoundStudioContext _context = context;

    public async Task<List<UserDto>> GetAllAsync()
    {
        return await _context.Users
            .Select(u => new UserDto
            {
                Id = u.Id,
                Fullname = u.Fullname,
                Email = u.Email,
                RoleId = u.RoleId,
                RoleName = u.Role.Name
            })
            .ToListAsync();
    }

    public async Task<UserDto> GetByIdAsync(int id)
    {
        var user = await _context.Users.FindAsync(id)
            ?? throw new KeyNotFoundException("User not found");

        return new UserDto
        {
            Id = user.Id,
            Fullname = user.Fullname,
            Email = user.Email,
            RoleId = user.RoleId,
            RoleName = user.Role.Name
        };
    }

    public async Task<UserDto> CreateAsync(CreateUserDto dto)
    {
        if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
            throw new InvalidOperationException("Email already exists");

        var user = new User
        {
            Fullname = dto.Fullname,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            RoleId = dto.RoleId
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return await GetByIdAsync(user.Id);
    }

    public async Task<UserDto> UpdateAsync(int id, UpdateUserDto dto)
    {
        var user = await _context.Users.FindAsync(id)
            ?? throw new KeyNotFoundException("User not found");

        if (!string.IsNullOrEmpty(dto.Fullname)) user.Fullname = dto.Fullname;
        if (!string.IsNullOrEmpty(dto.Email)) user.Email = dto.Email;
        if (!string.IsNullOrEmpty(dto.Password)) user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        if (dto.RoleId.HasValue)
            {
                var role = await _context.Roles.FindAsync(dto.RoleId.Value)
                        ?? throw new KeyNotFoundException("Role not found");
                user.RoleId = role.Id;
            }

        await _context.SaveChangesAsync();
        return await GetByIdAsync(user.Id);
    }

    public async Task DeleteAsync(int id)
    {
        var user = await _context.Users.FindAsync(id)
            ?? throw new KeyNotFoundException("User not found");

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
    }

    public async Task<LoginResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid credentials");

        var token = Convert.ToBase64String(Guid.NewGuid().ToByteArray());

        return new LoginResponseDto
        {
            Token = token,
            UserId = user.Id,
            Fullname = user.Fullname,
            RoleName = user.Role.Name
        };
    }
}
