using EquipmentMaintenanceApi.Api.Data;
using EquipmentMaintenanceApi.Api.DTOs;
using EquipmentMaintenanceApi.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EquipmentMaintenanceApi.Api.Controllers;

[ApiController]
[Route("api/maintenance-requests")]
public class MaintenanceRequestsController : ControllerBase
{
    private readonly AppDbContext _db;

    public MaintenanceRequestsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MaintenanceRequestResponseDto>>> GetAll(
        [FromQuery] MaintenanceRequestStatus? status)
    {
        var query = _db.MaintenanceRequests
            .Include(r => r.Equipment)
            .AsNoTracking();

        if (status is not null)
        {
            query = query.Where(r => r.Status == status);
        }

        var result = await query
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => ToDto(r))
            .ToListAsync();

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MaintenanceRequestResponseDto>> GetById(int id)
    {
        var request = await _db.MaintenanceRequests
            .Include(r => r.Equipment)
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id);

        return request is null ? NotFound() : Ok(ToDto(request));
    }

    [HttpPost]
    public async Task<ActionResult<MaintenanceRequestResponseDto>> Create(CreateMaintenanceRequestDto dto)
    {
        var equipmentExists = await _db.Equipment.AnyAsync(e => e.Id == dto.EquipmentId);
        if (!equipmentExists)
        {
            return BadRequest($"Equipment with id {dto.EquipmentId} was not found.");
        }

        var request = new MaintenanceRequest
        {
            EquipmentId = dto.EquipmentId,
            Title = dto.Title,
            Description = dto.Description,
            Priority = dto.Priority,
            Status = MaintenanceRequestStatus.New,
            CreatedAt = DateTime.UtcNow
        };

        _db.MaintenanceRequests.Add(request);
        await _db.SaveChangesAsync();

        await _db.Entry(request).Reference(r => r.Equipment).LoadAsync();
        return CreatedAtAction(nameof(GetById), new { id = request.Id }, ToDto(request));
    }

    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<MaintenanceRequestResponseDto>> UpdateStatus(
        int id, UpdateMaintenanceRequestStatusDto dto)
    {
        var request = await _db.MaintenanceRequests
            .Include(r => r.Equipment)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (request is null) return NotFound();

        request.Status = dto.Status;
        request.AssignedTo = dto.AssignedTo;
        if (dto.Status is MaintenanceRequestStatus.Completed or MaintenanceRequestStatus.Cancelled)
        {
            request.ResolvedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync();
        return Ok(ToDto(request));
    }

    private static MaintenanceRequestResponseDto ToDto(MaintenanceRequest r) => new(
        r.Id,
        r.EquipmentId,
        r.Equipment?.Name ?? string.Empty,
        r.Title,
        r.Description,
        r.Status,
        r.Priority,
        r.AssignedTo,
        r.CreatedAt,
        r.ResolvedAt);
}
