using SoundStudioApi.DTOs;

namespace SoundStudioApi.Services;

public interface IStudioService
{
    Task<List<StudioDto>> GetAllAsync();
    Task<StudioDto> GetByIdAsync(int id);
    Task<StudioDto> CreateAsync(CreateStudioDto dto);
    Task<StudioDto> UpdateAsync(int id, UpdateStudioDto dto);
    Task DeleteAsync(int id);
}
