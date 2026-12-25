using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using monitor_equipos.Data;
using monitor_equipos.DTOs.HistorialEquipo;

namespace monitor_equipos.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HistorialEquipoController : ControllerBase
{
    private readonly AppDbContext _context;

    public HistorialEquipoController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<HistorialEquipoDto>>> GetHistorial()
    {
        var historial = await _context.HistorialEquipos
            .AsNoTracking()
            .OrderByDescending(h => h.Fecha)
            .Select(h => new HistorialEquipoDto
            {
                Id = h.Id,
                EquipoId = h.EquipoId,
                TipoEvento = h.TipoEvento,
                Fecha = h.Fecha,
                Descripcion = h.Descripcion,
                UbicacionAnteriorId = h.UbicacionAnteriorId,
                UbicacionNuevaId = h.UbicacionNuevaId,
                EstadoAnteriorId = h.EstadoAnteriorId,
                EstadoNuevoId = h.EstadoNuevoId
            })
            .ToListAsync();

        return Ok(historial);
    }

    [HttpGet("equipo/{equipoId:int}")]
    public async Task<ActionResult<IEnumerable<HistorialEquipoDto>>> GetHistorialEquipo(int equipoId)
    {
        if (!await _context.Equipos.AnyAsync(e => e.Id == equipoId))
        {
            return NotFound("El equipo no existe.");
        }

        var historial = await _context.HistorialEquipos
            .AsNoTracking()
            .Where(h => h.EquipoId == equipoId)
            .OrderByDescending(h => h.Fecha)
            .Select(h => new HistorialEquipoDto
            {
                Id = h.Id,
                EquipoId = h.EquipoId,
                TipoEvento = h.TipoEvento,
                Fecha = h.Fecha,
                Descripcion = h.Descripcion,
                UbicacionAnteriorId = h.UbicacionAnteriorId,
                UbicacionNuevaId = h.UbicacionNuevaId,
                EstadoAnteriorId = h.EstadoAnteriorId,
                EstadoNuevoId = h.EstadoNuevoId
            })
            .ToListAsync();

        return Ok(historial);
    }
}
