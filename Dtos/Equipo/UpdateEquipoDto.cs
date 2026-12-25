using System.ComponentModel.DataAnnotations;

namespace monitor_equipos.DTOs.Equipo;

public class UpdateEquipoDto
{
    [Required]
    public string Codigo { get; set; } = string.Empty;

    [Required]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    public string Serie { get; set; } = string.Empty;

    [Required]
    public string Descripcion { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int ModeloId { get; set; }

    [Range(1, int.MaxValue)]
    public int UbicacionId { get; set; }

    [Range(1, int.MaxValue)]
    public int TipoEquipoId { get; set; }

    [Range(1, int.MaxValue)]
    public int EstadoEquipoId { get; set; }
    public bool Activo { get; set; } = true;
}
