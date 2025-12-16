using Microsoft.EntityFrameworkCore;
using SoundStudioApi.Data;
using SoundStudioApi.Models;

namespace SoundStudioApi.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly SoundStudioContext _context;

    public BookingRepository(SoundStudioContext context)
    {
        _context = context;
    }

    public async Task<List<Booking>> GetAllAsync()
    {
        return await _context.Bookings
            .Include(b => b.Service)
            .Include(b => b.Customer)
            .ToListAsync();
    }

    public async Task<Booking?> GetByIdAsync(int id)
    {
        return await _context.Bookings.FindAsync(id);
    }

    public async Task AddAsync(Booking booking)
    {
        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();
    }
}
