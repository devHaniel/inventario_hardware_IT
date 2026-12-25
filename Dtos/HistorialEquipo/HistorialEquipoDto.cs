using System;

namespace monitor_equipos.DTOs.HistorialEquipo;

public class HistorialEquipoDto
{
    public int Id { get; set; }
    public int EquipoId { get; set; }
    public string TipoEvento { get; set; } = string.Empty;
    public DateTimeOffset Fecha { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public int? UbicacionAnteriorId { get; set; }
    public int? UbicacionNuevaId { get; set; }
    public int? EstadoAnteriorId {get; set;}
    public int? EstadoNuevoId {get; set;}
}
