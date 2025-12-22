using Microsoft.EntityFrameworkCore;
using SoundStudioApi.Data;
using SoundStudioApi.DTOs;
using SoundStudioApi.Models;

namespace SoundStudioApi.Services;

public class StudioService(SoundStudioContext context) : IStudioService
{
    private readonly SoundStudioContext _context = context;

    public async Task<List<StudioDto>> GetAllAsync()
    {
        return await _context.Studios
            .Select(s => new StudioDto
            {
                Id = s.Id,
                Name = s.Name,
                Address = s.Address,
                Phone = s.Phone
            })
            .ToListAsync();
    }

    public async Task<StudioDto> GetByIdAsync(int id)
    {
        var studio = await _context.Studios.FindAsync(id)
            ?? throw new KeyNotFoundException("Studio not found");

        return new StudioDto
        {
            Id = studio.Id,
            Name = studio.Name,
            Address = studio.Address,
            Phone = studio.Phone
        };
    }

    public async Task<StudioDto> CreateAsync(CreateStudioDto dto)
    {
        var studio = new Studio
        {
            Name = dto.Name,
            Address = dto.Address,
            Phone = dto.Phone
        };

        _context.Studios.Add(studio);
        await _context.SaveChangesAsync();

        return await GetByIdAsync(studio.Id);
    }

    public async Task<StudioDto> UpdateAsync(int id, UpdateStudioDto dto)
    {
        var studio = await _context.Studios.FindAsync(id)
            ?? throw new KeyNotFoundException("Studio not found");

        if (!string.IsNullOrEmpty(dto.Name)) studio.Name = dto.Name;
        if (!string.IsNullOrEmpty(dto.Address)) studio.Address = dto.Address;
        if (!string.IsNullOrEmpty(dto.Phone)) studio.Phone = dto.Phone;

        await _context.SaveChangesAsync();
        return await GetByIdAsync(studio.Id);
    }

    public async Task DeleteAsync(int id)
    {
        var studio = await _context.Studios.FindAsync(id)
            ?? throw new KeyNotFoundException("Studio not found");

        _context.Studios.Remove(studio);
        await _context.SaveChangesAsync();
    }
}
