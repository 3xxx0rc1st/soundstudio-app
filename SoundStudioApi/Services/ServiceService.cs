using Microsoft.EntityFrameworkCore;
using SoundStudioApi.Data;
using SoundStudioApi.DTOs;
using SoundStudioApi.Models;

namespace SoundStudioApi.Services;

public class ServiceService(SoundStudioContext context) : IServiceService
{
    private readonly SoundStudioContext _context = context;

    public async Task<List<ServiceListDto>> GetAllAsync()
    {
        return await _context.Services
            .Select(s => new ServiceListDto
            {
                Id = s.Id,
                Name = s.Name,
                Price = s.Price,
                IsHourly = s.IsHourly
            })
            .ToListAsync();
    }

    public async Task<ServiceDetailsDto> GetByIdAsync(int id)
    {
        var service = await _context.Services.FindAsync(id)
                ?? throw new KeyNotFoundException("Service not found");

        return new ServiceDetailsDto
        {
            Id = service.Id,
            Name = service.Name,
            Price = service.Price,
            IsHourly = service.IsHourly
        };
    }

    public async Task<ServiceDetailsDto> CreateAsync(CreateServiceDto dto)
    {
        var service = new Service
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            IsHourly = dto.IsHourly
        };

        _context.Services.Add(service);
        await _context.SaveChangesAsync();

        return await GetByIdAsync(service.Id);
    }

    public async Task<ServiceDetailsDto> UpdateAsync(int id, UpdateServiceDto dto)
    {
        var service = await _context.Services.FindAsync(id)
            ?? throw new KeyNotFoundException("Service not found");
        
        service.Name = dto.Name;
        service.Description = dto.Description;
        service.Price = dto.Price;
        service.IsHourly = dto.IsHourly;

        await _context.SaveChangesAsync();
        
        return await GetByIdAsync(service.Id);
    }

    public async Task DeleteAsync(int id)
    {
        var service = await _context.Services.FindAsync(id)
            ?? throw new KeyNotFoundException("Service not found");

        _context.Services.Remove(service);
        await _context.SaveChangesAsync();
    }
}