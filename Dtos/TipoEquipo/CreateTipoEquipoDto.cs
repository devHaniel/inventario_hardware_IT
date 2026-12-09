using System.ComponentModel.DataAnnotations;

namespace monitor_equipos.DTOs.TipoEquipo;

public class CreateTipoEquipoDto
{
    [Required]
    public string Codigo { get; set; } = string.Empty;

    [Required]
    public string Nombre { get; set; } = string.Empty;
}
