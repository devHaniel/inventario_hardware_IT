using System.ComponentModel.DataAnnotations;

namespace monitor_equipos.DTOs.Reparacion;

public class UpdateReparacionDto
{
    [Required]
    public string Motivo { get; set; } = string.Empty;
    public string Diagnostico { get; set; } = string.Empty;
    public string Solucion { get; set; } = string.Empty;
    public string Tecnico { get; set; } = string.Empty;
    [Range(0, double.MaxValue)]
    public decimal Costo { get; set; }
    public bool Activo { get; set; } = true;
}
