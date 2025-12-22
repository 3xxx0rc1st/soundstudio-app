using Microsoft.AspNetCore.Mvc;
using SoundStudioApi.DTOs;
using SoundStudioApi.Services;

namespace SoundStudioApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicesController(IServiceService service) : ControllerBase
{
    private readonly IServiceService _service = service;

    [HttpGet]
    public async Task<ActionResult<List<ServiceListDto>>> GetAll()
    {
        var services = await _service.GetAllAsync();
        return Ok(services);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ServiceDetailsDto>> GetById(int id)
    {
        try
        {
            var service = await _service.GetByIdAsync(id);
            return Ok(service);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    public async Task<ActionResult<ServiceDetailsDto>> Create(CreateServiceDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ServiceDetailsDto>> Update(int id, UpdateServiceDto dto)
    {
        try
        {
            var updated = await _service.UpdateAsync(id, dto);
            return Ok(updated);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
