using System;

namespace monitor_equipos.Models;

public class Reparacion
{
    public int Id {get; set;}
    public string Codigo {get; set;} = string.Empty;
    public int EquipoId {get; set;}
    public Equipo? Equipo {get; set;}
    public DateTimeOffset FechaIngreso {get; set;} = DateTimeOffset.UtcNow;
    public DateTimeOffset? FechaSalida {get; set;}
    public string Motivo {get; set;} = string.Empty;
    public string Diagnostico {get; set;} = string.Empty;
    public string Solucion {get; set;} = string.Empty;
    public string Tecnico {get; set;} = string.Empty;
    public decimal Costo {get; set;}
    public bool Activo {get; set;} = true;
}
