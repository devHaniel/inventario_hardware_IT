using System.ComponentModel.DataAnnotations;

namespace monitor_equipos.DTOs.Marca;

public class UpdateMarcaDto
{
    [Required]
    public string Nombre { get; set; } = string.Empty;
}
