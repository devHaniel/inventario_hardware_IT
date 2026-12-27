namespace monitor_equipos.DTOs.Dashboard;

public class EstadoEquipoResumenDto
{
    public int EstadoEquipoId { get; set; }
    public string Estado { get; set; } = string.Empty;
    public int TotalEquipos { get; set; }
}
