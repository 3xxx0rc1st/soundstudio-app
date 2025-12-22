using Microsoft.EntityFrameworkCore;
using SoundStudioApi.Data;
using SoundStudioApi.DTOs;
using SoundStudioApi.Models;

namespace SoundStudioApi.Services;

public class BookingService(SoundStudioContext context) : IBookingService
{
    private readonly SoundStudioContext _context = context;

    public async Task<List<BookingListDto>> GetAllAsync(int? statusId)
    {
        var query = _context.Bookings
            .Include(b => b.Studio)
            .Include(b => b.Service)
            .Include(b => b.Status)
            .AsQueryable();

        if (statusId.HasValue)
        {
            query = query.Where(b => b.BookingStatusId == statusId.Value);
        }

        return await query
            .Select(b => new BookingListDto
            {
                Id = b.Id,
                ScheduledAt = b.ScheduledAt,
                Duration = b.Duration,
                StudioName = b.Studio.Name,
                ServiceName = b.Service.Name,
                BookingStatusId = b.BookingStatusId,
                BookingStatusName = b.Status.Name
            })
            .ToListAsync();
    }


    public async Task<BookingDetailsDto> GetByIdAsync(int id)
    {
        var booking = await _context.Bookings
            .Include(b => b.Customer)
            .Include(b => b.Manager)
            .Include(b => b.Producer)
            .Include(b => b.Studio)
            .Include(b => b.Service)
            .Include(b => b.Status)
            .FirstOrDefaultAsync(b => b.Id == id)
                ?? throw new KeyNotFoundException("Booking not found");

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
            ServiceName = booking.Service.Name,

            BookingStatusId = booking.BookingStatusId,
            BookingStatusName = booking.Status.Name
        };
    }

    public async Task<BookingDetailsDto> CreateAsync(CreateBookingDto dto)
    {
        var service = await _context.Services.FindAsync(dto.ServiceId)
            ?? throw new KeyNotFoundException("Service not found");

        var pendingStatus = await _context.BookingStatuses
            .FirstOrDefaultAsync(s => s.Name == "Pending")
            ?? throw new KeyNotFoundException("Pending status not found");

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
            BookingStatusId = pendingStatus.Id,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        return await GetByIdAsync(booking.Id);
    }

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

        if (dto.BookingStatusId.HasValue)
        {
            var status = await _context.BookingStatuses.FindAsync(dto.BookingStatusId.Value)
                        ?? throw new KeyNotFoundException("Booking status not found");
            booking.BookingStatusId = status.Id;
        }

        booking.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await GetByIdAsync(booking.Id);
    }


    public async Task DeleteAsync(int id)
    {
        var booking = await _context.Bookings.FindAsync(id)
            ?? throw new KeyNotFoundException("Booking not found");

        _context.Bookings.Remove(booking);
        await _context.SaveChangesAsync();
    }
}
