namespace SoundStudioApi.DTOs;

public class BookingListDto
{
    public int Id { get; set; }
    public DateTime ScheduledAt { get; set; }
    public TimeSpan Duration { get; set; }
    public string StudioName { get; set; } = null!;
    public string ServiceName { get; set; } = null!;
    public int BookingStatusId { get; set; }
    public string BookingStatusName { get; set; } = null!;
}

public class BookingDetailsDto
{
    public int Id { get; set; }
    public DateTime ScheduledAt { get; set; }
    public TimeSpan Duration { get; set; }
    public decimal Price { get; set; }

    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = null!;

    public int? ManagerId { get; set; }
    public string? ManagerName { get; set; }

    public int? ProducerId { get; set; }
    public string? ProducerName { get; set; }

    public int StudioId { get; set; }
    public string StudioName { get; set; } = null!;

    public int ServiceId { get; set; }
    public string ServiceName { get; set; } = null!;

    public int BookingStatusId { get; set; }
    public string BookingStatusName { get; set; } = null!;
}

public class CreateBookingDto
{
    public int CustomerId { get; set; }
    public int? ManagerId { get; set; }
    public int? ProducerId { get; set; }
    public int StudioId { get; set; }
    public int ServiceId { get; set; }
    public DateTime ScheduledAt { get; set; }
    public TimeSpan Duration { get; set; }
}

public class UpdateBookingDto
{
    public int? ManagerId { get; set; }
    public int? ProducerId { get; set; }
    public int StudioId { get; set; }
    public int ServiceId { get; set; }
    public DateTime ScheduledAt { get; set; }
    public TimeSpan Duration { get; set; }
    public int? BookingStatusId { get; set; }
    public string BookingStatusName { get; set; } = null!;
}
