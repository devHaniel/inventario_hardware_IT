namespace monitor_equipos.DTOs.Ubicacion;

public class UbicacionDto
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Piso { get; set; } = string.Empty;
    public string Salon { get; set; } = string.Empty;
    public string UbicacionFisica { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
}
