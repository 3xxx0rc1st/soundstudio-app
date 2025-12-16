using SoundStudioApi.Data;
using SoundStudioApi.DTOs;
using SoundStudioApi.Models;
using Microsoft.EntityFrameworkCore;

namespace SoundStudioApi.Services;

public class BookingService
{
    private readonly SoundStudioContext _context;

    public BookingService(SoundStudioContext context)
    {
        _context = context;
    }

    public IEnumerable<Booking> GetAll()
    {
        return _context.Bookings
            .Include(b => b.Customer)
            .Include(b => b.Studio)
            .Include(b => b.Service)
            .ToList();
    }

    public Booking? GetById(int id)
    {
        return _context.Bookings
            .Include(b => b.Customer)
            .Include(b => b.Studio)
            .Include(b => b.Service)
            .FirstOrDefault(b => b.Id == id);
    }

    public Booking Create(BookingDto dto)
    {
        var booking = new Booking
        {
            ServiceId = dto.ServiceId,
            StudioId = dto.StudioId,
            CustomerId = dto.CustomerId,
            ScheduledAt = dto.ScheduledAt,
            Price = dto.Price,
            Status = dto.Status
        };

        _context.Bookings.Add(booking);
        _context.SaveChanges();
        return booking;
    }

    public bool Update(int id, BookingDto dto)
    {
        var booking = _context.Bookings.Find(id);
        if (booking == null) return false;

        booking.ServiceId = dto.ServiceId;
        booking.StudioId = dto.StudioId;
        booking.CustomerId = dto.CustomerId;
        booking.ScheduledAt = dto.ScheduledAt;
        booking.Price = dto.Price;
        booking.Status = dto.Status;

        _context.SaveChanges();
        return true;
    }

    public bool Delete(int id)
    {
        var booking = _context.Bookings.Find(id);
        if (booking == null) return false;

        _context.Bookings.Remove(booking);
        _context.SaveChanges();
        return true;
    }
}
