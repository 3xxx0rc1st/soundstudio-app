namespace SoundStudioApi.DTOs;

public class BookingDto
{
    public int ServiceId { get; set; }
    public int StudioId { get; set; }
    public int CustomerId { get; set; }
    public DateTime ScheduledAt { get; set; }
    public decimal Price { get; set; }
    public string Status { get; set; } = "Pending";
}
