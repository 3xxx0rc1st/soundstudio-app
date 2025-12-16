using System.Collections.Generic;

namespace SoundStudioApi.Models
{
    public class Service
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public TimeSpan Duration { get; set; }

        // Навигационные свойства
        public ICollection<Booking>? Bookings { get; set; }
    }
}