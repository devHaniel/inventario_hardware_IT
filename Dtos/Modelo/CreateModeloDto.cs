using System.ComponentModel.DataAnnotations;

namespace monitor_equipos.DTOs.Modelo;

public class CreateModeloDto
{
    [Required]
    public string Nombre { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int MarcaId { get; set; }
}
