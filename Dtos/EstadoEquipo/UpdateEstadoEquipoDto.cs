using System.ComponentModel.DataAnnotations;

namespace monitor_equipos.DTOs.EstadoEquipo;

public class UpdateEstadoEquipoDto
{
    [Required]
    public string Codigo { get; set; } = string.Empty;

    [Required]
    public string Nombre { get; set; } = string.Empty;
}
