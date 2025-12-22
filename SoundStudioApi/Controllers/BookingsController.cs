using Microsoft.AspNetCore.Mvc;
using SoundStudioApi.DTOs;
using SoundStudioApi.Services;

namespace SoundStudioApi.Controllers;



[ApiController]
[Route("api/[controller]")]
public class BookingsController(IBookingService service) : ControllerBase
{   
    private readonly IBookingService _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? statusId)
    {
        return Ok(await _service.GetAllAsync(statusId));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BookingDetailsDto>> GetById(int id)
        => Ok(await _service.GetByIdAsync(id));

    [HttpPost]
    public async Task<IActionResult> Create(CreateBookingDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateBookingDto dto)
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
