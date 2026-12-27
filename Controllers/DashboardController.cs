using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using monitor_equipos.Data;
using monitor_equipos.DTOs.Dashboard;

namespace monitor_equipos.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly AppDbContext _context;

    public DashboardController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<DashboardDto>> GetDashboard()
    {
        var totalEquipos = await _context.Equipos.CountAsync();
        var equiposActivos = await _context.Equipos.CountAsync(e => e.Activo);

        var dashboard = new DashboardDto
        {
            TotalEquipos = totalEquipos,
            EquiposActivos = equiposActivos,
            EquiposInactivos = totalEquipos - equiposActivos,
            EquiposPorEstado = await _context.EstadoEquipos
                .AsNoTracking()
                .OrderBy(e => e.Nombre)
                .Select(e => new EstadoEquipoResumenDto
                {
                    EstadoEquipoId = e.Id,
                    Estado = e.Nombre,
                    TotalEquipos = e.Equipos.Count
                })
                .ToListAsync(),
            UltimosHistoriales = await _context.HistorialEquipos
                .AsNoTracking()
                .OrderByDescending(h => h.Fecha)
                .ThenByDescending(h => h.Id)
                .Take(5)
                .Select(h => new HistorialDashboardDto
                {
                    Id = h.Id,
                    EquipoId = h.EquipoId,
                    EquipoCodigo = h.Equipo!.Codigo,
                    EquipoNombre = h.Equipo.Nombre,
                    TipoEvento = h.TipoEvento,
                    Fecha = h.Fecha,
                    Descripcion = h.Descripcion,
                    UbicacionAnteriorId = h.UbicacionAnteriorId,
                    UbicacionNuevaId = h.UbicacionNuevaId,
                    EstadoAnteriorId = h.EstadoAnteriorId,
                    EstadoNuevoId = h.EstadoNuevoId
                })
                .ToListAsync()
        };

        return Ok(dashboard);
    }
}
