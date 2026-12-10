using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using monitor_equipos.Data;
using monitor_equipos.DTOs.EstadoEquipo;
using monitor_equipos.Models;

namespace monitor_equipos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EstadoEquipoController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<EstadoEquipoController> _logger;

        public EstadoEquipoController(AppDbContext context, ILogger<EstadoEquipoController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EstadoEquipoDto>>> GetEstado()
        {
            return await _context.EstadoEquipos.Select( e => new EstadoEquipoDto
            {
                Id = e.Id,
                Codigo = e.Codigo,
                Nombre = e.Nombre
            }
            ).ToListAsync();
        }

        [HttpGet("{codigo}")]
        public async Task<ActionResult<EstadoEquipoDto>> GetEstadoCodigo(string codigo)
        {   
            if (string.IsNullOrWhiteSpace(codigo))
            {
                return BadRequest("El código es obligatorio.");
            }

            var estado = await _context.EstadoEquipos
                .AsNoTracking()
                .FirstOrDefaultAsync(e => EF.Functions.ILike(e.Codigo, codigo.Trim()));
            if (estado == null)
            {
                _logger.LogWarning(
                    "EstadoEquipo con código {Codigo} no encontrado.",
                    codigo
                );

                return NotFound();
            }

            return Ok(new EstadoEquipoDto
            {
                Id = estado.Id,
                Codigo = estado.Codigo,
                Nombre = estado.Nombre
            });
        }

        [HttpPost]
        public async Task<ActionResult<EstadoEquipoDto>> CreateEstadoEquipo(
            [FromBody] CreateEstadoEquipoDto dto)
        {
            if (dto == null)
            {
                _logger.LogWarning("Cuerpo nulo.");
                return BadRequest();
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var estado = new EstadoEquipo()
                {
                    Codigo = $"{Guid.NewGuid()}",
                    Nombre = dto.Nombre
                };

                await _context.EstadoEquipos.AddAsync(estado);
                await _context.SaveChangesAsync();

                estado.Codigo = $"EST-{estado.Id}";

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var response = new EstadoEquipoDto
                {
                    Id = estado.Id,
                    Codigo = estado.Codigo,
                    Nombre = estado.Nombre
                };

                return CreatedAtAction(
                    nameof(GetEstado),
                    new { id = estado.Id },
                    response
                );
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                _logger.LogError(ex, "Error al crear el estado del equipo.");

                return StatusCode(500, "Error al registrar el estado.");
            }
        
        }

        [HttpPut("{codigo}")]
        public async Task<ActionResult<EstadoEquipoDto>> UpdateEstadoEquipo(
            string codigo,
            [FromBody] UpdateEstadoEquipoDto dto)
        {
            if (dto == null)
            {
                return BadRequest();
            }

            var estado = await _context.EstadoEquipos
                .FirstOrDefaultAsync(e => e.Codigo == codigo.Trim().ToUpper());

            if (estado == null)
            {
                _logger.LogWarning("EstadoEquipo con código {Codigo} no encontrado.", codigo);
                return NotFound();
            }

            estado.Nombre = dto.Nombre;

            await _context.SaveChangesAsync();

            return Ok(new EstadoEquipoDto
            {
                Id = estado.Id,
                Codigo = estado.Codigo,
                Nombre = estado.Nombre
            });
        }

        [HttpDelete("{codigo}")]
        public async Task<IActionResult> DeleteEstadoEquipo(string codigo)
        {
            var estado = await _context.EstadoEquipos
                .FirstOrDefaultAsync(e => e.Codigo == codigo.Trim().ToUpper());

            if (estado == null)
            {
                _logger.LogWarning("EstadoEquipo con código {Codigo} no encontrado.", codigo);
                return NotFound();
            }

            _context.EstadoEquipos.Remove(estado);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}