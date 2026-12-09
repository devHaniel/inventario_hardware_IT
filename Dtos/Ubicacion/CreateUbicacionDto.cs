using System.ComponentModel.DataAnnotations;

namespace monitor_equipos.DTOs.Ubicacion;

public class CreateUbicacionDto
{
    [Required]
    public string Codigo { get; set; } = string.Empty;

    [Required]
    public string Piso { get; set; } = string.Empty;

    [Required]
    public string Salon { get; set; } = string.Empty;

    [Required]
    public string UbicacionFisica { get; set; } = string.Empty;

    [Required]
    public string Descripcion { get; set; } = string.Empty;
}
