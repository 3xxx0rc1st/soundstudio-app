using System.Collections.Generic;

namespace SoundStudioApi.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Fullname { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public Role Role { get; set; }

        // Навигационные свойства (опционально)
        public ICollection<Booking>? CustomerBookings { get; set; }
        public ICollection<Booking>? ManagerBookings { get; set; }
        public ICollection<Booking>? ProducerBookings { get; set; }
    }
}