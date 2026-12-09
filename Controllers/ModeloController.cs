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
            return await _context.Modelos.Select(m => new ModeloDto
            {
                Id = m.Id,
                Nombre = m.Nombre,
                MarcaId = m.MarcaId
            }).ToListAsync();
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
            var marca = await _context.Marcas.AnyAsync(m => m.Id == dto.MarcaId);

            if(!marca)
            {
                 _logger.LogWarning("Marca with ID {Id} not found for update.", dto.MarcaId);
                return NotFound();
            }
            
            if(dto == null)
            {
                _logger.LogWarning("Cuerpo nulo.");
                return NotFound();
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

    }
}