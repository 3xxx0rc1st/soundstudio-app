using SoundStudioApi.DTOs;

namespace SoundStudioApi.Services;
public interface IBookingService
{
    Task<List<BookingListDto>> GetAllAsync(int? statusId);
    Task<BookingDetailsDto> GetByIdAsync(int id);
    Task<BookingDetailsDto> CreateAsync(CreateBookingDto dto);
    Task<BookingDetailsDto> UpdateAsync(int id, UpdateBookingDto dto);
    Task DeleteAsync(int id);
}