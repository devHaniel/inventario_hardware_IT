using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using monitor_equipos.Data;
using monitor_equipos.DTOs.Reparacion;
using monitor_equipos.Models;

namespace monitor_equipos.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReparacionController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<ReparacionController> _logger;

    public ReparacionController(AppDbContext context, ILogger<ReparacionController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReparacionDto>>> GetReparaciones()
    {
        var reparaciones = await _context.Reparaciones
            .AsNoTracking()
            .OrderByDescending(r => r.FechaIngreso)
            .Select(r => ToDto(r))
            .ToListAsync();

        return Ok(reparaciones);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReparacionDto>> GetReparacion(int id)
    {
        var reparacion = await _context.Reparaciones.FindAsync(id);
        if (reparacion == null)
        {
            return NotFound();
        }

        return Ok(ToDto(reparacion));
    }

    [HttpGet("equipo/{equipoId:int}")]
    public async Task<ActionResult<IEnumerable<ReparacionDto>>> GetReparacionesEquipo(int equipoId)
    {
        if (!await _context.Equipos.AnyAsync(e => e.Id == equipoId))
        {
            return NotFound("El equipo no existe.");
        }

        var reparaciones = await _context.Reparaciones
            .AsNoTracking()
            .Where(r => r.EquipoId == equipoId)
            .OrderByDescending(r => r.FechaIngreso)
            .Select(r => ToDto(r))
            .ToListAsync();

        return Ok(reparaciones);
    }

    [HttpPost]
    public async Task<ActionResult<ReparacionDto>> CreateReparacion([FromBody] CreateReparacionDto dto)
    {
        var equipo = await _context.Equipos.FindAsync(dto.EquipoId);
        if (equipo == null)
        {
            return BadRequest($"El equipo con ID {dto.EquipoId} no existe.");
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var reparacion = new Reparacion
            {
                EquipoId = dto.EquipoId,
                Codigo = $"{Guid.NewGuid()}",
                FechaIngreso = DateTimeOffset.UtcNow,
                Motivo = dto.Motivo,
                Diagnostico = dto.Diagnostico,
                Solucion = dto.Solucion,
                Tecnico = dto.Tecnico,
                Costo = dto.Costo,
                Activo = true
            };

            await _context.Reparaciones.AddAsync(reparacion);
            await _context.SaveChangesAsync();
            reparacion.Codigo = $"REP-{reparacion.Id}";
            await _context.SaveChangesAsync();

            _context.HistorialEquipos.Add(new HistorialEquipo
            {
                EquipoId = equipo.Id,
                TipoEvento = "Reparacion",
                Descripcion = $"Se registro la reparacion {reparacion.Codigo}: {dto.Motivo}"
            });
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();
            return CreatedAtAction(nameof(GetReparacion), new { id = reparacion.Id }, ToDto(reparacion));
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Error al crear la reparacion.");
            return StatusCode(500, "Error al registrar la reparacion.");
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ReparacionDto>> UpdateReparacion(int id, [FromBody] UpdateReparacionDto dto)
    {
        var reparacion = await _context.Reparaciones.FindAsync(id);
        if (reparacion == null)
        {
            return NotFound();
        }

        var cambioActivo = reparacion.Activo != dto.Activo;
        reparacion.Motivo = dto.Motivo;
        reparacion.Diagnostico = dto.Diagnostico;
        reparacion.Solucion = dto.Solucion;
        reparacion.Tecnico = dto.Tecnico;
        reparacion.Costo = dto.Costo;
        reparacion.Activo = dto.Activo;

        if (!dto.Activo)
        {
            reparacion.FechaSalida ??= DateTimeOffset.UtcNow;
        }
        else
        {
            reparacion.FechaSalida = null;
        }

        if (cambioActivo)
        {
            _context.HistorialEquipos.Add(new HistorialEquipo
            {
                EquipoId = reparacion.EquipoId,
                TipoEvento = dto.Activo ? "Reparacion reabierta" : "Reparacion finalizada",
                Descripcion = $"La reparacion {reparacion.Codigo} fue {(dto.Activo ? "reabierta" : "finalizada")}."
            });
        }

        await _context.SaveChangesAsync();
        return Ok(ToDto(reparacion));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteReparacion(int id)
    {
        var reparacion = await _context.Reparaciones.FindAsync(id);
        if (reparacion == null)
        {
            return NotFound();
        }

        _context.Reparaciones.Remove(reparacion);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private static ReparacionDto ToDto(Reparacion reparacion)
    {
        return new ReparacionDto
        {
            Id = reparacion.Id,
            Codigo = reparacion.Codigo,
            EquipoId = reparacion.EquipoId,
            FechaIngreso = reparacion.FechaIngreso,
            FechaSalida = reparacion.FechaSalida,
            Motivo = reparacion.Motivo,
            Diagnostico = reparacion.Diagnostico,
            Solucion = reparacion.Solucion,
            Tecnico = reparacion.Tecnico,
            Costo = reparacion.Costo,
            Activo = reparacion.Activo
        };
    }
}
