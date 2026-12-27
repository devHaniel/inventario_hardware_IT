using System.ComponentModel.DataAnnotations;

namespace monitor_equipos.DTOs.Mantenimiento;

public class UpdateMantenimientoDto
{
    public List<int>? EquipoIds { get; set; }

    [Range(1, int.MaxValue)]
    public int? EquipoId { get; set; }

    [Required]
    [MaxLength(500)]
    public string Descripcion { get; set; } = string.Empty;

    [Required]
    public DateTimeOffset? FechaProgramada { get; set; }

    public DateTimeOffset? FechaInicio { get; set; }
    public DateTimeOffset? FechaFin { get; set; }

    [Required]
    [MaxLength(50)]
    public string Estado { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string Prioridad { get; set; } = string.Empty;

    [Range(0, double.MaxValue)]
    public decimal Costo { get; set; }

    [MaxLength(2000)]
    public string Observaciones { get; set; } = string.Empty;

    [Required]
    [RegularExpression("(?i)^(preventivo|correctivo)$",
        ErrorMessage = "El tipo debe ser Preventivo o Correctivo.")]
    public string Tipo { get; set; } = string.Empty;
}
