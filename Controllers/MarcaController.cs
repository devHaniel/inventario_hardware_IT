using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using monitor_equipos.Data;
using monitor_equipos.DTOs.Marca;
using monitor_equipos.Models;

namespace monitor_equipos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MarcaController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<MarcaController> _logger;

        public MarcaController(AppDbContext context, ILogger<MarcaController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MarcaDto>>> GetMarcas()
        {
            return await _context.Marcas.Select(m => new MarcaDto
            {
                Id = m.Id,
                Nombre = m.Nombre
            }).ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MarcaDto>> GetMarca(int id)
        {
            var marca = await _context.Marcas.FindAsync(id);

            if (marca == null)
            {
                _logger.LogWarning("Marca with ID {Id} not found.", id);
                return NotFound();
            }

            return new MarcaDto
            {
                Id = marca.Id,
                Nombre = marca.Nombre
            };
        }

        [HttpPost]
        public async Task<ActionResult<MarcaDto>> CreateMarca(CreateMarcaDto marcaDto)
        {
            var marca = new Marca
            {
                Nombre = marcaDto.Nombre
            };  
        
            await _context.Marcas.AddAsync(marca);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMarca), new { id = marca.Id }, new MarcaDto
            {
                Id = marca.Id,
                Nombre = marca.Nombre
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMarca(int id, UpdateMarcaDto marcaDto)
        {
            var marca = await _context.Marcas.FindAsync(id);

            if (marca == null)
            {
                _logger.LogWarning("Marca with ID {Id} not found for update.", id);
                return NotFound();
            }

            marca.Nombre = marcaDto.Nombre;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMarca(int id)
        {
            var marca = await _context.Marcas.FindAsync(id);
            if (marca == null)
            {
                return NotFound();
            }

            _context.Marcas.Remove(marca);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}