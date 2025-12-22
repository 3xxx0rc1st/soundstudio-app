using Microsoft.AspNetCore.Mvc;
using SoundStudioApi.DTOs;
using SoundStudioApi.Services;

namespace SoundStudioApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudiosController(IStudioService service) : ControllerBase
{
    private readonly IStudioService _service = service;

    [HttpGet]
    public async Task<ActionResult<List<StudioDto>>> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<StudioDto>> GetById(int id)
    {
        try
        {
            return Ok(await _service.GetByIdAsync(id));
        }
        catch
        {
            return NotFound();
        }
    }

    [HttpPost]
    public async Task<ActionResult<StudioDto>> Create(CreateStudioDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<StudioDto>> Update(int id, UpdateStudioDto dto)
    {
        try
        {
            var updated = await _service.UpdateAsync(id, dto);
            return Ok(updated);
        }
        catch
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
        catch
        {
            return NotFound();
        }
    }
}
