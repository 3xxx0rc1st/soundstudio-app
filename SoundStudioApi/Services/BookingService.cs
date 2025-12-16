using Microsoft.EntityFrameworkCore;
using SoundStudioApi.Data;
using SoundStudioApi.DTOs;
using SoundStudioApi.Models;

namespace SoundStudioApi.Services;

public class BookingService
{
    private readonly SoundStudioContext _context;

    public BookingService(SoundStudioContext context)
    {
        _context = context;
    }

    // Получить все бронирования
    public async Task<List<BookingListDto>> GetAllAsync()
    {
        return await _context.Bookings
            .Include(b => b.Studio)
            .Include(b => b.Service)
            .Select(b => new BookingListDto
            {
                Id = b.Id,
                ScheduledAt = b.ScheduledAt,
                Duration = b.Duration,
                StudioName = b.Studio.Name,
                ServiceName = b.Service.Name
            })
            .ToListAsync();
    }

    // Получить одно бронирование с деталями
    public async Task<BookingDetailsDto> GetByIdAsync(int id)
    {
        var booking = await _context.Bookings
            .Include(b => b.Customer)
            .Include(b => b.Manager)
            .Include(b => b.Producer)
            .Include(b => b.Studio)
            .Include(b => b.Service)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null)
            throw new KeyNotFoundException("Booking not found");

        return new BookingDetailsDto
        {
            Id = booking.Id,
            ScheduledAt = booking.ScheduledAt,
            Duration = booking.Duration,
            Price = booking.Price,

            CustomerId = booking.CustomerId,
            CustomerName = booking.Customer.Fullname,

            ManagerId = booking.ManagerId,
            ManagerName = booking.Manager?.Fullname,

            ProducerId = booking.ProducerId,
            ProducerName = booking.Producer?.Fullname,

            StudioId = booking.StudioId,
            StudioName = booking.Studio.Name,

            ServiceId = booking.ServiceId,
            ServiceName = booking.Service.Name
        };
    }

    // Создать бронирование
    public async Task<BookingDetailsDto> CreateAsync(CreateBookingDto dto)
    {
        var service = await _context.Services.FindAsync(dto.ServiceId)
            ?? throw new KeyNotFoundException("Service not found");

        var booking = new Booking
        {
            CustomerId = dto.CustomerId,
            ManagerId = dto.ManagerId,
            ProducerId = dto.ProducerId,
            StudioId = dto.StudioId,
            ServiceId = dto.ServiceId,
            ScheduledAt = dto.ScheduledAt,
            Duration = dto.Duration,
            Price = service.IsHourly ? service.Price * (decimal)dto.Duration.TotalHours : service.Price,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Status = "Pending"
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        return await GetByIdAsync(booking.Id);
    }

    // Обновить бронирование
    public async Task<BookingDetailsDto> UpdateAsync(int id, UpdateBookingDto dto)
    {
        var booking = await _context.Bookings.FindAsync(id)
            ?? throw new KeyNotFoundException("Booking not found");

        var service = await _context.Services.FindAsync(dto.ServiceId)
            ?? throw new KeyNotFoundException("Service not found");

        booking.ManagerId = dto.ManagerId;
        booking.ProducerId = dto.ProducerId;
        booking.StudioId = dto.StudioId;
        booking.ServiceId = dto.ServiceId;
        booking.ScheduledAt = dto.ScheduledAt;
        booking.Duration = dto.Duration;
        booking.Price = service.IsHourly ? service.Price * (decimal)dto.Duration.TotalHours : service.Price;
        booking.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await GetByIdAsync(booking.Id);
    }

    // Удалить бронирование
    public async Task DeleteAsync(int id)
    {
        var booking = await _context.Bookings.FindAsync(id)
            ?? throw new KeyNotFoundException("Booking not found");

        _context.Bookings.Remove(booking);
        await _context.SaveChangesAsync();
    }
}
