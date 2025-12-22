using Microsoft.EntityFrameworkCore;
using SoundStudioApi.Data;

namespace SoundStudioApi.Services;


public class BookingStatusUpdater(IServiceScopeFactory scopeFactory) : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory = scopeFactory;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<SoundStudioContext>();

            var completedStatus = await context.BookingStatuses
                .FirstOrDefaultAsync(s => s.Name == "Completed", cancellationToken: stoppingToken)
                ?? throw new InvalidOperationException("Completed status not found");

            var now = DateTime.UtcNow;

            var expiredBookings = await context.Bookings
                .Where(b =>
                    b.BookingStatusId != completedStatus.Id &&
                    b.ScheduledAt + b.Duration < now)
                .ToListAsync(stoppingToken);

            foreach (var booking in expiredBookings)
            {
                booking.BookingStatusId = completedStatus.Id;
                booking.UpdatedAt = now;
            }

            if (expiredBookings.Count != 0)
                await context.SaveChangesAsync(stoppingToken);

            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}
