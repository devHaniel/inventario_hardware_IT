namespace monitor_equipos.DTOs.Equipo;

public class EquipoDto
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Serie { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public int ModeloId { get; set; }
    public int UbicacionId { get; set; }
    public int TipoEquipoId { get; set; }
    public int EstadoEquipoId { get; set; }
    public bool Activo { get; set; }
}
