using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using monitor_equipos.Data;
using monitor_equipos.DTOs.Equipo;
using monitor_equipos.Models;

namespace monitor_equipos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EquipoController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<EquipoController> _logger;

        public EquipoController(AppDbContext context, ILogger<EquipoController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EquipoDto>>> GetEquipos()
        {
            var equipos = await _context.Equipos
                .AsNoTracking()
                .Select(e => new EquipoDto
                {
                    Id = e.Id,
                    Codigo = e.Codigo,
                    Nombre = e.Nombre,
                    Serie = e.Serie,
                    Descripcion = e.Descripcion,
                    ModeloId = e.ModeloId,
                    UbicacionId = e.UbicacionId,
                    TipoEquipoId = e.TipoEquipoId,
                    EstadoEquipoId = e.EstadoEquipoId,
                    Activo = e.Activo
                })
                .ToListAsync();

            return Ok(equipos);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<EquipoDto>> GetEquipo(int id)
        {
            var equipo = await _context.Equipos
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);

            if (equipo == null)
            {
                _logger.LogWarning("Equipo con ID {Id} no encontrado.", id);
                return NotFound();
            }

            return Ok(ToDto(equipo));
        }

        [HttpGet("codigo/{codigo}")]
        public async Task<ActionResult<EquipoDto>> GetEquipoCodigo(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
            {
                return BadRequest("El codigo es obligatorio.");
            }

            var equipo = await _context.Equipos
                .AsNoTracking()
                .FirstOrDefaultAsync(e => EF.Functions.ILike(e.Codigo, codigo.Trim()));

            if (equipo == null)
            {
                return NotFound();
            }

            return Ok(ToDto(equipo));
        }

        [HttpPost]
        public async Task<ActionResult<EquipoDto>> CreateEquipo([FromBody] CreateEquipoDto dto)
        {
            if (dto == null)
            {
                _logger.LogWarning("Cuerpo nulo.");
                return BadRequest();
            }

            var error = await ValidarReferencias(dto.ModeloId, dto.UbicacionId,
                dto.TipoEquipoId, dto.EstadoEquipoId);
            if (error != null)
            {
                return BadRequest(error);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var equipo = new Equipo
                {
                    Codigo = $"{Guid.NewGuid()}",
                    Nombre = dto.Nombre,
                    Serie = dto.Serie,
                    Descripcion = dto.Descripcion,
                    ModeloId = dto.ModeloId,
                    UbicacionId = dto.UbicacionId,
                    TipoEquipoId = dto.TipoEquipoId,
                    EstadoEquipoId = dto.EstadoEquipoId,
                    Activo = dto.Activo
                };

                await _context.Equipos.AddAsync(equipo);
                await _context.SaveChangesAsync();

                equipo.Codigo = $"EQU-{equipo.Id}";
                await _context.SaveChangesAsync();

                _context.HistorialEquipos.Add(new HistorialEquipo
                {
                    EquipoId = equipo.Id,
                    TipoEvento = "Creacion",
                    Descripcion = $"Se registro el equipo {equipo.Codigo}.",
                    UbicacionNuevaId = equipo.UbicacionId,
                    EstadoNuevoId = equipo.EstadoEquipoId
                });
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return CreatedAtAction(
                    nameof(GetEquipo),
                    new { id = equipo.Id },
                    ToDto(equipo));
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error al crear el equipo.");
                return StatusCode(500, "Error al registrar el equipo.");
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateEquipo(int id, [FromBody] UpdateEquipoDto dto)
        {
            if (dto == null)
            {
                return BadRequest();
            }

            var equipo = await _context.Equipos.FindAsync(id);
            if (equipo == null)
            {
                _logger.LogWarning("Equipo con ID {Id} no encontrado.", id);
                return NotFound();
            }

            var error = await ValidarReferencias(dto.ModeloId, dto.UbicacionId,
                dto.TipoEquipoId, dto.EstadoEquipoId);
            if (error != null)
            {
                return BadRequest(error);
            }

            var codigo = dto.Codigo.Trim();
            if (await _context.Equipos.AnyAsync(e =>
                e.Id != id && e.Codigo.ToUpper() == codigo.ToUpper()))
            {
                return Conflict("Ya existe otro equipo con ese codigo.");
            }

            var ubicacionAnteriorId = equipo.UbicacionId;
            var estadoAnteriorId = equipo.EstadoEquipoId;
            var activoAnterior = equipo.Activo;

            equipo.Codigo = codigo;
            equipo.Nombre = dto.Nombre;
            equipo.Serie = dto.Serie;
            equipo.Descripcion = dto.Descripcion;
            equipo.ModeloId = dto.ModeloId;
            equipo.UbicacionId = dto.UbicacionId;
            equipo.TipoEquipoId = dto.TipoEquipoId;
            equipo.EstadoEquipoId = dto.EstadoEquipoId;
            equipo.Activo = dto.Activo;

            await _context.SaveChangesAsync();

            if (ubicacionAnteriorId != equipo.UbicacionId)
            {
                _context.HistorialEquipos.Add(new HistorialEquipo
                {
                    EquipoId = equipo.Id,
                    TipoEvento = "Cambio de ubicacion",
                    Descripcion = $"El equipo cambio de ubicacion.",
                    UbicacionAnteriorId = ubicacionAnteriorId,
                    UbicacionNuevaId = equipo.UbicacionId
                });
            }

            if (estadoAnteriorId != equipo.EstadoEquipoId)
            {
                _context.HistorialEquipos.Add(new HistorialEquipo
                {
                    EquipoId = equipo.Id,
                    TipoEvento = "Cambio de estado",
                    Descripcion = $"El estado del equipo cambio.",
                    EstadoAnteriorId = estadoAnteriorId,
                    EstadoNuevoId = equipo.EstadoEquipoId
                });
            }

            if (activoAnterior != equipo.Activo)
            {
                _context.HistorialEquipos.Add(new HistorialEquipo
                {
                    EquipoId = equipo.Id,
                    TipoEvento = equipo.Activo ? "Activacion" : "Baja",
                    Descripcion = equipo.Activo
                        ? "El equipo fue marcado como activo."
                        : "El equipo fue marcado como dado de baja."
                });
            }

            await _context.SaveChangesAsync();

            return Ok(ToDto(equipo));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteEquipo(int id)
        {
            var equipo = await _context.Equipos.FindAsync(id);
            if (equipo == null)
            {
                _logger.LogWarning("Equipo con ID {Id} no encontrado.", id);
                return NotFound();
            }

            _context.Equipos.Remove(equipo);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private async Task<string?> ValidarReferencias(
            int modeloId,
            int ubicacionId,
            int tipoEquipoId,
            int estadoEquipoId)
        {
            if (!await _context.Modelos.AnyAsync(m => m.Id == modeloId))
            {
                return $"El modelo con ID {modeloId} no existe.";
            }

            if (!await _context.Ubicaciones.AnyAsync(u => u.Id == ubicacionId))
            {
                return $"La ubicacion con ID {ubicacionId} no existe.";
            }

            if (!await _context.TipoEquipos.AnyAsync(t => t.Id == tipoEquipoId))
            {
                return $"El tipo de equipo con ID {tipoEquipoId} no existe.";
            }

            if (!await _context.EstadoEquipos.AnyAsync(e => e.Id == estadoEquipoId))
            {
                return $"El estado de equipo con ID {estadoEquipoId} no existe.";
            }

            return null;
        }

        private static EquipoDto ToDto(Equipo equipo)
        {
            return new EquipoDto
            {
                Id = equipo.Id,
                Codigo = equipo.Codigo,
                Nombre = equipo.Nombre,
                Serie = equipo.Serie,
                Descripcion = equipo.Descripcion,
                ModeloId = equipo.ModeloId,
                UbicacionId = equipo.UbicacionId,
                TipoEquipoId = equipo.TipoEquipoId,
                EstadoEquipoId = equipo.EstadoEquipoId,
                Activo = equipo.Activo
            };
        }
    }
}
