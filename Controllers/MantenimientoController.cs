using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using monitor_equipos.Data;
using monitor_equipos.DTOs.Mantenimiento;
using monitor_equipos.Models;

namespace monitor_equipos.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MantenimientoController : ControllerBase
{
    private readonly AppDbContext _context;

    public MantenimientoController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MantenimientoDto>>> GetMantenimientos()
    {
        var mantenimientos = await _context.Mantenimientos
            .AsNoTracking()
            .Include(m => m.Equipos)
            .OrderBy(m => m.FechaProgramada)
            .ThenBy(m => m.Id)
            .ToListAsync();

        return Ok(mantenimientos.Select(ToDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MantenimientoDto>> GetMantenimiento(int id)
    {
        var mantenimiento = await _context.Mantenimientos
            .AsNoTracking()
            .Include(m => m.Equipos)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (mantenimiento == null)
        {
            return NotFound();
        }

        return Ok(ToDto(mantenimiento));
    }

    [HttpGet("equipo/{equipoId:int}")]
    public async Task<ActionResult<IEnumerable<MantenimientoDto>>> GetMantenimientosEquipo(int equipoId)
    {
        if (!await _context.Equipos.AnyAsync(e => e.Id == equipoId))
        {
            return NotFound("El equipo no existe.");
        }

        var mantenimientos = await _context.Mantenimientos
            .AsNoTracking()
            .Include(m => m.Equipos)
            .Where(m => m.Equipos.Any(e => e.EquipoId == equipoId))
            .OrderBy(m => m.FechaProgramada)
            .ThenBy(m => m.Id)
            .ToListAsync();

        return Ok(mantenimientos.Select(ToDto));
    }

    [HttpPost]
    public async Task<ActionResult<MantenimientoDto>> CreateMantenimiento(
        [FromBody] CreateMantenimientoDto dto)
    {
        var equipoIds = ObtenerEquipoIds(dto.EquipoIds, dto.EquipoId, out var errorEquipoIds);
        if (errorEquipoIds != null)
        {
            return BadRequest(errorEquipoIds);
        }

        var errorCampos = ValidarCampos(dto.Descripcion, dto.Estado, dto.Prioridad, dto.Tipo);
        if (errorCampos != null)
        {
            return BadRequest(errorCampos);
        }

        if (!dto.FechaProgramada.HasValue)
        {
            return BadRequest("La fecha programada es obligatoria.");
        }

        var errorFechas = ValidarFechas(dto.FechaInicio, dto.FechaFin);
        if (errorFechas != null)
        {
            return BadRequest(errorFechas);
        }

        var cantidadEquipos = await _context.Equipos.CountAsync(e => equipoIds.Contains(e.Id));
        if (cantidadEquipos != equipoIds.Count)
        {
            return BadRequest("Uno o varios equipos no existen.");
        }

        var mantenimiento = new Mantenimiento
        {
            Descripcion = dto.Descripcion.Trim(),
            FechaProgramada = dto.FechaProgramada.Value,
            FechaInicio = dto.FechaInicio,
            FechaFin = dto.FechaFin,
            Estado = dto.Estado.Trim(),
            Prioridad = dto.Prioridad.Trim(),
            Costo = dto.Costo,
            Observaciones = dto.Observaciones?.Trim() ?? string.Empty,
            Tipo = NormalizarTipo(dto.Tipo),
            Equipos = equipoIds
                .Select(equipoId => new MantenimientoEquipo { EquipoId = equipoId })
                .ToList()
        };

        _context.Mantenimientos.Add(mantenimiento);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetMantenimiento),
            new { id = mantenimiento.Id },
            ToDto(mantenimiento));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<MantenimientoDto>> UpdateMantenimiento(
        int id,
        [FromBody] UpdateMantenimientoDto dto)
    {
        var mantenimiento = await _context.Mantenimientos
            .Include(m => m.Equipos)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (mantenimiento == null)
        {
            return NotFound();
        }

        var equipoIds = ObtenerEquipoIds(dto.EquipoIds, dto.EquipoId, out var errorEquipoIds);
        if (errorEquipoIds != null)
        {
            return BadRequest(errorEquipoIds);
        }

        var errorCampos = ValidarCampos(dto.Descripcion, dto.Estado, dto.Prioridad, dto.Tipo);
        if (errorCampos != null)
        {
            return BadRequest(errorCampos);
        }

        if (!dto.FechaProgramada.HasValue)
        {
            return BadRequest("La fecha programada es obligatoria.");
        }

        var errorFechas = ValidarFechas(dto.FechaInicio, dto.FechaFin);
        if (errorFechas != null)
        {
            return BadRequest(errorFechas);
        }

        var cantidadEquipos = await _context.Equipos.CountAsync(e => equipoIds.Contains(e.Id));
        if (cantidadEquipos != equipoIds.Count)
        {
            return BadRequest("Uno o varios equipos no existen.");
        }

        mantenimiento.Descripcion = dto.Descripcion.Trim();
        mantenimiento.FechaProgramada = dto.FechaProgramada.Value;
        mantenimiento.FechaInicio = dto.FechaInicio;
        mantenimiento.FechaFin = dto.FechaFin;
        mantenimiento.Estado = dto.Estado.Trim();
        mantenimiento.Prioridad = dto.Prioridad.Trim();
        mantenimiento.Costo = dto.Costo;
        mantenimiento.Observaciones = dto.Observaciones?.Trim() ?? string.Empty;
        mantenimiento.Tipo = NormalizarTipo(dto.Tipo);

        var equipoIdsActuales = mantenimiento.Equipos
            .Select(e => e.EquipoId)
            .ToHashSet();
        var equipoIdsSolicitados = equipoIds.ToHashSet();

        foreach (var asociacion in mantenimiento.Equipos
            .Where(e => !equipoIdsSolicitados.Contains(e.EquipoId))
            .ToList())
        {
            mantenimiento.Equipos.Remove(asociacion);
            _context.MantenimientoEquipos.Remove(asociacion);
        }

        foreach (var equipoId in equipoIds.Where(id => !equipoIdsActuales.Contains(id)))
        {
            mantenimiento.Equipos.Add(new MantenimientoEquipo { EquipoId = equipoId });
        }

        await _context.SaveChangesAsync();

        return Ok(ToDto(mantenimiento));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteMantenimiento(int id)
    {
        var mantenimiento = await _context.Mantenimientos.FindAsync(id);
        if (mantenimiento == null)
        {
            return NotFound();
        }

        _context.Mantenimientos.Remove(mantenimiento);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static string? ValidarCampos(string descripcion, string estado, string prioridad, string tipo)
    {
        if (string.IsNullOrWhiteSpace(descripcion) ||
            string.IsNullOrWhiteSpace(estado) ||
            string.IsNullOrWhiteSpace(prioridad) ||
            string.IsNullOrWhiteSpace(tipo))
        {
            return "Descripcion, estado, prioridad y tipo son obligatorios.";
        }

        return null;
    }

    private static List<int> ObtenerEquipoIds(
        List<int>? equipoIds,
        int? equipoId,
        out string? error)
    {
        var ids = equipoIds?.ToList() ?? new List<int>();
        if (ids.Count == 0 && equipoId.HasValue)
        {
            ids.Add(equipoId.Value);
        }

        if (ids.Count == 0)
        {
            error = "Debe especificar al menos un equipo en equipoIds.";
            return ids;
        }

        if (ids.Any(id => id <= 0))
        {
            error = "Los IDs de equipo deben ser mayores que cero.";
            return ids;
        }

        if (ids.Distinct().Count() != ids.Count)
        {
            error = "No se permiten IDs de equipo duplicados.";
            return ids;
        }

        if (equipoIds != null && equipoIds.Count > 0 &&
            equipoId.HasValue && !ids.Contains(equipoId.Value))
        {
            error = "El equipoId individual debe estar incluido en equipoIds.";
            return ids;
        }

        error = null;
        return ids;
    }

    private static string? ValidarFechas(DateTimeOffset? fechaInicio, DateTimeOffset? fechaFin)
    {
        if (fechaFin.HasValue && !fechaInicio.HasValue)
        {
            return "La fecha de inicio es obligatoria cuando se especifica una fecha de fin.";
        }

        if (fechaInicio.HasValue && fechaFin.HasValue && fechaFin.Value < fechaInicio.Value)
        {
            return "La fecha de fin no puede ser anterior a la fecha de inicio.";
        }

        return null;
    }

    private static string NormalizarTipo(string tipo)
    {
        return tipo.Trim().Equals("Preventivo", StringComparison.OrdinalIgnoreCase)
            ? "Preventivo"
            : "Correctivo";
    }

    private static MantenimientoDto ToDto(Mantenimiento mantenimiento)
    {
        var equipoIds = mantenimiento.Equipos
            .Select(e => e.EquipoId)
            .OrderBy(id => id)
            .ToList();

        return new MantenimientoDto
        {
            Id = mantenimiento.Id,
            EquipoId = equipoIds.Count == 1 ? equipoIds[0] : null,
            EquipoIds = equipoIds,
            Descripcion = mantenimiento.Descripcion,
            FechaProgramada = mantenimiento.FechaProgramada,
            FechaInicio = mantenimiento.FechaInicio,
            FechaFin = mantenimiento.FechaFin,
            Estado = mantenimiento.Estado,
            Prioridad = mantenimiento.Prioridad,
            Costo = mantenimiento.Costo,
            Observaciones = mantenimiento.Observaciones,
            Tipo = mantenimiento.Tipo
        };
    }
}
