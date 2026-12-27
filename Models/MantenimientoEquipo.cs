namespace monitor_equipos.Models;

public class MantenimientoEquipo
{
    public int MantenimientoId { get; set; }
    public Mantenimiento? Mantenimiento { get; set; }
    public int EquipoId { get; set; }
    public Equipo? Equipo { get; set; }
}
