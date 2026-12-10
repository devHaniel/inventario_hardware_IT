using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using monitor_equipos.Data;
using monitor_equipos.DTOs.TipoEquipo;
using monitor_equipos.Models;

namespace monitor_equipos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TipoEquipoController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<TipoEquipoController> _logger;

        public TipoEquipoController(AppDbContext context, ILogger<TipoEquipoController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoEquipoDto>>> GetTipos()
        {
            return await _context.TipoEquipos
                .AsNoTracking()
                .Select(t => new TipoEquipoDto
                {
                    Id = t.Id,
                    Codigo = t.Codigo,
                    Nombre = t.Nombre
                })
                .ToListAsync();
        }

        [HttpGet("{codigo}")]
        public async Task<ActionResult<TipoEquipoDto>> GetTipoCodigo(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
            {
                return BadRequest("El código es obligatorio.");
            }

            var tipo = await _context.TipoEquipos
                .AsNoTracking()
                .FirstOrDefaultAsync(t => EF.Functions.ILike(t.Codigo, codigo.Trim()));

            if (tipo == null)
            {
                _logger.LogWarning(
                    "TipoEquipo con código {Codigo} no encontrado.",
                    codigo
                );

                return NotFound();
            }

            return Ok(new TipoEquipoDto
            {
                Id = tipo.Id,
                Codigo = tipo.Codigo,
                Nombre = tipo.Nombre
            });
        }

        [HttpPost]
        public async Task<ActionResult<TipoEquipoDto>> CreateTipoEquipo(
            [FromBody] CreateTipoEquipoDto dto)
        {
            if (dto == null)
            {
                _logger.LogWarning("Cuerpo nulo.");
                return BadRequest();
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var tipo = new TipoEquipo
                {
                    Codigo = $"{Guid.NewGuid()}",
                    Nombre = dto.Nombre
                };

                await _context.TipoEquipos.AddAsync(tipo);
                await _context.SaveChangesAsync();

                var codigo = $"TIP-{tipo.Id}";
                tipo.Codigo = codigo;
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var response = new TipoEquipoDto
                {
                    Id = tipo.Id,
                    Codigo = tipo.Codigo,
                    Nombre = tipo.Nombre
                };

                return CreatedAtAction(
                    nameof(GetTipoCodigo),
                    new { codigo = tipo.Codigo },
                    response
                );
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                _logger.LogError(ex, "Error al crear el tipo de equipo.");

                return StatusCode(500, "Error al registrar el tipo.");
            }
        }

        [HttpPut("{codigo}")]
        public async Task<ActionResult<TipoEquipoDto>> UpdateTipoEquipo(
            string codigo,
            [FromBody] UpdateTipoEquipoDto dto)
        {
            if (dto == null)
            {
                return BadRequest();
            }

            var tipo = await _context.TipoEquipos
                .FirstOrDefaultAsync(t => t.Codigo == codigo.Trim().ToUpper());

            if (tipo == null)
            {
                _logger.LogWarning("TipoEquipo con código {Codigo} no encontrado.", codigo);
                return NotFound();
            }

            tipo.Nombre = dto.Nombre;

            await _context.SaveChangesAsync();

            return Ok(new TipoEquipoDto
            {
                Id = tipo.Id,
                Codigo = tipo.Codigo,
                Nombre = tipo.Nombre
            });
        }

        [HttpDelete("{codigo}")]
        public async Task<IActionResult> DeleteTipoEquipo(string codigo)
        {
            var tipo = await _context.TipoEquipos
                .FirstOrDefaultAsync(t => t.Codigo == codigo.Trim().ToUpper());

            if (tipo == null)
            {
                _logger.LogWarning("TipoEquipo con código {Codigo} no encontrado.", codigo);
                return NotFound();
            }

            _context.TipoEquipos.Remove(tipo);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteTipoEquipoById(int id)
        {
            var tipo = await _context.TipoEquipos.FindAsync(id);

            if (tipo == null)
            {
                _logger.LogWarning("TipoEquipo con ID {Id} no encontrado.", id);
                return NotFound();
            }

            _context.TipoEquipos.Remove(tipo);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
