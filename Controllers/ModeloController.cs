using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using monitor_equipos.Data;
using monitor_equipos.DTOs.Modelo;
using monitor_equipos.Models;

namespace monitor_equipos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ModeloController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ModeloController> _logger;

        public ModeloController(AppDbContext context, ILogger<ModeloController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ModeloDto>>> GetModelos()
        {
            return await _context.Modelos
                .AsNoTracking()
                .OrderByDescending(m => m.Marca!.Nombre)
                .ThenByDescending(m => m.Nombre)
                .ThenByDescending(m => m.Id)
                .Select(m => new ModeloDto
                {
                    Id = m.Id,
                    Nombre = m.Nombre,
                    MarcaId = m.MarcaId
                })
                .ToListAsync();
        }

        [HttpGet("marca/{marcaId:int}")]
        public async Task<ActionResult<IEnumerable<ModeloDto>>> GetModelosPorMarca(int marcaId)
        {
            if (!await _context.Marcas.AnyAsync(m => m.Id == marcaId))
            {
                return NotFound($"La marca con ID {marcaId} no existe.");
            }

            var modelos = await _context.Modelos
                .AsNoTracking()
                .Where(m => m.MarcaId == marcaId)
                .OrderByDescending(m => m.Nombre)
                .ThenByDescending(m => m.Id)
                .Select(m => new ModeloDto
                {
                    Id = m.Id,
                    Nombre = m.Nombre,
                    MarcaId = m.MarcaId
                })
                .ToListAsync();

            return Ok(modelos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ModeloDto?>> GetModelo(int id)
        {
            var modelo = await _context.Modelos.FindAsync(id);

            if (modelo == null)
            {
                _logger.LogWarning("Modelo with ID {Id} not found.", id);
                return NotFound();
            }

            return new ModeloDto
            {
                Id = modelo.Id,
                Nombre = modelo.Nombre,
                MarcaId = modelo.MarcaId
            };
        }

        [HttpPost]
        public async Task<ActionResult<ModeloDto>> CreateModelo([FromBody] CreateModeloDto dto)
        {
            if(dto == null)
            {
                _logger.LogWarning("Cuerpo nulo.");
                return BadRequest();
            }

            var marcaExiste = await _context.Marcas.AnyAsync(m => m.Id == dto.MarcaId);
            if (!marcaExiste)
            {
                return BadRequest($"La marca con ID {dto.MarcaId} no existe.");
            }

            var modelo = new Modelo()
            {
                Nombre = dto.Nombre,
                MarcaId = dto.MarcaId
            };

            await _context.AddAsync(modelo);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetModelo), new { id = modelo.Id }, new ModeloDto
            {
                Id = modelo.Id,
                Nombre = modelo.Nombre,
                MarcaId = modelo.MarcaId
            });
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ModeloDto>> UpdateModelo(int id, [FromBody] UpdateModeloDto dto)
        {
            if (dto == null)
            {
                return BadRequest();
            }

            var modelo = await _context.Modelos.FindAsync(id);
            if (modelo == null)
            {
                _logger.LogWarning("Modelo con ID {Id} no encontrado.", id);
                return NotFound();
            }

            var marcaExiste = await _context.Marcas.AnyAsync(m => m.Id == dto.MarcaId);
            if (!marcaExiste)
            {
                return BadRequest($"La marca con ID {dto.MarcaId} no existe.");
            }

            modelo.Nombre = dto.Nombre;
            modelo.MarcaId = dto.MarcaId;

            await _context.SaveChangesAsync();

            return Ok(new ModeloDto
            {
                Id = modelo.Id,
                Nombre = modelo.Nombre,
                MarcaId = modelo.MarcaId
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteModelo(int id)
        {
            var modelo = await _context.Modelos.FindAsync(id);
            if (modelo == null)
            {
                _logger.LogWarning("Modelo con ID {Id} no encontrado.", id);
                return NotFound();
            }

            _context.Modelos.Remove(modelo);
            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}