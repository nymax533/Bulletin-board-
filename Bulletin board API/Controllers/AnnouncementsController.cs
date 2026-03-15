using Bulletin_board_API.DTOs;
using Bulletin_board_API.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bulletin_board_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnnouncementsController : ControllerBase
{
    private readonly IAnnouncementService _service;

    public AnnouncementsController(IAnnouncementService service)
    {
        _service = service;
    }

    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var announcements = await _service.GetAllAsync();
        return Ok(announcements);
    }

    
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var announcement = await _service.GetByIdAsync(id);
        if (announcement is null)
            return NotFound(new { message = $"Оголошення з Id={id} не знайдено." });

        return Ok(announcement);
    }

    
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AnnouncementCreateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var newId = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = newId }, new { id = newId });
    }

    
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] AnnouncementUpdateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var updated = await _service.UpdateAsync(id, dto);
        if (!updated)
            return NotFound(new { message = $"Оголошення з Id={id} не знайдено." });

        return NoContent();
    }

    
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted)
            return NotFound(new { message = $"Оголошення з Id={id} не знайдено." });

        return NoContent();
    }
}
