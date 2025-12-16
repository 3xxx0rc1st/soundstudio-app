using Microsoft.AspNetCore.Mvc;
using SoundStudioApi.Services;
using SoundStudioApi.DTOs;

namespace SoundStudioApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly BookingService _bookingService;

    public BookingsController(BookingService bookingService)
    {
        _bookingService = bookingService;
    }

    // GET /api/bookings
    [HttpGet]
    public IActionResult GetAll()
    {
        var bookings = _bookingService.GetAll();
        return Ok(bookings);
    }

    // GET /api/bookings/{id}
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var booking = _bookingService.GetById(id);
        if (booking == null) return NotFound();
        return Ok(booking);
    }

    // POST /api/bookings
    [HttpPost]
    public IActionResult Create([FromBody] BookingDto dto)
    {
        var booking = _bookingService.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = booking.Id }, booking);
    }

    // PUT /api/bookings/{id}
    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] BookingDto dto)
    {
        var updated = _bookingService.Update(id, dto);
        if (!updated) return NotFound();
        return NoContent();
    }

    // DELETE /api/bookings/{id}
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var deleted = _bookingService.Delete(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
