namespace monitor_equipos.DTOs.Mantenimiento;

public class MantenimientoDto
{
    public int Id { get; set; }
    public int? EquipoId { get; set; }
    public List<int> EquipoIds { get; set; } = new();
    public string Descripcion { get; set; } = string.Empty;
    public DateTimeOffset FechaProgramada { get; set; }
    public DateTimeOffset? FechaInicio { get; set; }
    public DateTimeOffset? FechaFin { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string Prioridad { get; set; } = string.Empty;
    public decimal Costo { get; set; }
    public string Observaciones { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
}
