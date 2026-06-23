using EquipmentMaintenanceApi.Api.Data;
using EquipmentMaintenanceApi.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EquipmentMaintenanceApi.Api.Controllers;

[ApiController]
[Route("api/equipment")]
public class EquipmentController : ControllerBase
{
    private readonly AppDbContext _db;

    public EquipmentController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Equipment>>> GetAll()
    {
        return Ok(await _db.Equipment.AsNoTracking().ToListAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Equipment>> GetById(int id)
    {
        var equipment = await _db.Equipment.FindAsync(id);
        return equipment is null ? NotFound() : Ok(equipment);
    }

    [HttpPost]
    public async Task<ActionResult<Equipment>> Create(Equipment equipment)
    {
        _db.Equipment.Add(equipment);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = equipment.Id }, equipment);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var equipment = await _db.Equipment.FindAsync(id);
        if (equipment is null) return NotFound();

        _db.Equipment.Remove(equipment);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
