namespace SoundStudioApi.Models
{
    public class BookingStatus
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
