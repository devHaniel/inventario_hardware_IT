using System.ComponentModel.DataAnnotations;

namespace monitor_equipos.DTOs.EstadoEquipo;

public class UpdateEstadoEquipoDto
{

    [Required]
    public string Nombre { get; set; } = string.Empty;
}
