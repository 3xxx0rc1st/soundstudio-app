using System;

namespace SoundStudioApi.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public int ServiceId { get; set; }
        public Service Service { get; set; } = null!; 

        public int StudioId { get; set; }
        public Studio Studio { get; set; } = null!; 

        public int CustomerId { get; set; }
        public User Customer { get; set; } = null!; 

        public int? ManagerId { get; set; }
        public User? Manager { get; set; }

        public int? ProducerId { get; set; }
        public User? Producer { get; set; }

        public DateTime ScheduledAt { get; set; }
        public string Status { get; set; } = "Pending";

        public TimeSpan Duration { get; set; } = TimeSpan.Zero; 

        public decimal Price { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}