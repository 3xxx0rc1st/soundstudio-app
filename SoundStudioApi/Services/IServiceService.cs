using SoundStudioApi.DTOs;

namespace SoundStudioApi.Services;
public interface IServiceService
{
    Task<List<ServiceListDto>> GetAllAsync();
    Task<ServiceDetailsDto> GetByIdAsync(int id);
    Task<ServiceDetailsDto> CreateAsync(CreateServiceDto dto);
    Task<ServiceDetailsDto> UpdateAsync(int id, UpdateServiceDto dto);
    Task DeleteAsync(int id);
}