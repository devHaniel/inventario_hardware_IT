using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using monitor_equipos.Data;
using monitor_equipos.DTOs.Ubicacion;
using monitor_equipos.Models;

namespace monitor_equipos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UbicacionController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<UbicacionController> _logger;

        public UbicacionController(AppDbContext context, ILogger<UbicacionController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UbicacionDto>>> GetUbicaciones()
        {
            return await _context.Ubicaciones
                .AsNoTracking()
                .Select(u => new UbicacionDto
                {
                    Id = u.Id,
                    Codigo = u.Codigo,
                    Piso = u.Piso,
                    Salon = u.Salon,
                    UbicacionFisica = u.UbicacionFisica,
                    Descripcion = u.Descripcion
                })
                .ToListAsync();
        }

        [HttpGet("{codigo}")]
        public async Task<ActionResult<UbicacionDto>> GetUbicacionCodigo(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
            {
                return BadRequest("El código es obligatorio.");
            }

            var ubicacion = await _context.Ubicaciones
                .AsNoTracking()
                .FirstOrDefaultAsync(u => EF.Functions.ILike(u.Codigo, codigo.Trim()));

            if (ubicacion == null)
            {
                _logger.LogWarning("Ubicacion con código {Codigo} no encontrada.", codigo);
                return NotFound();
            }

            return Ok(ToDto(ubicacion));
        }

        [HttpPost]
        public async Task<ActionResult<UbicacionDto>> CreateUbicacion(
            [FromBody] CreateUbicacionDto dto)
        {
            if (dto == null)
            {
                _logger.LogWarning("Cuerpo nulo.");
                return BadRequest();
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {

                var ubicacion = new Ubicacion
                {
                    Codigo = $"{Guid.NewGuid()}",
                    Piso = dto.Piso,
                    Salon = dto.Salon,
                    UbicacionFisica = dto.UbicacionFisica,
                    Descripcion = dto.Descripcion
                };

                await _context.Ubicaciones.AddAsync(ubicacion);
                await _context.SaveChangesAsync();

                var codigo = $"UBI-{ubicacion.Id}";
                ubicacion.Codigo = codigo;
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var response = ToDto(ubicacion);
                return CreatedAtAction(
                    nameof(GetUbicacionCodigo),
                    new { codigo = ubicacion.Codigo },
                    response
                );
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error al crear la ubicación.");
                return StatusCode(500, "Error al registrar la ubicación.");
            }
        }

        [HttpPut("{codigo}")]
        public async Task<ActionResult<UbicacionDto>> UpdateUbicacion(
            string codigo,
            [FromBody] UpdateUbicacionDto dto)
        {
            if (dto == null)
            {
                return BadRequest();
            }

            var ubicacion = await _context.Ubicaciones
                .FirstOrDefaultAsync(u => EF.Functions.ILike(u.Codigo, codigo.Trim()));

            if (ubicacion == null)
            {
                _logger.LogWarning("Ubicacion con código {Codigo} no encontrada.", codigo);
                return NotFound();
            }

            ubicacion.Piso = dto.Piso;
            ubicacion.Salon = dto.Salon;
            ubicacion.UbicacionFisica = dto.UbicacionFisica;
            ubicacion.Descripcion = dto.Descripcion;

            await _context.SaveChangesAsync();

            return Ok(ToDto(ubicacion));
        }

        [HttpDelete("{codigo}")]
        public async Task<IActionResult> DeleteUbicacion(string codigo)
        {
            var ubicacion = await _context.Ubicaciones
                .FirstOrDefaultAsync(u => EF.Functions.ILike(u.Codigo, codigo.Trim()));

            if (ubicacion == null)
            {
                _logger.LogWarning("Ubicacion con código {Codigo} no encontrada.", codigo);
                return NotFound();
            }

            _context.Ubicaciones.Remove(ubicacion);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteUbicacionById(int id)
        {
            var ubicacion = await _context.Ubicaciones.FindAsync(id);

            if (ubicacion == null)
            {
                _logger.LogWarning("Ubicacion con ID {Id} no encontrada.", id);
                return NotFound();
            }

            _context.Ubicaciones.Remove(ubicacion);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private static UbicacionDto ToDto(Ubicacion ubicacion)
        {
            return new UbicacionDto
            {
                Id = ubicacion.Id,
                Codigo = ubicacion.Codigo,
                Piso = ubicacion.Piso,
                Salon = ubicacion.Salon,
                UbicacionFisica = ubicacion.UbicacionFisica,
                Descripcion = ubicacion.Descripcion
            };
        }
    }
}
