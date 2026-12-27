namespace monitor_equipos.DTOs.Dashboard;

public class DashboardDto
{
    public int TotalEquipos { get; set; }
    public int EquiposActivos { get; set; }
    public int EquiposInactivos { get; set; }
    public List<EstadoEquipoResumenDto> EquiposPorEstado { get; set; } = new();
    public List<HistorialDashboardDto> UltimosHistoriales { get; set; } = new();
}
