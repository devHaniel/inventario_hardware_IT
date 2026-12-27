using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace monitor_equipos.Models
{
    public class Equipo
    {
        public int Id {get; set;}
        public string Codigo {get; set;} = string.Empty;
        public string Nombre {get; set;} = string.Empty;
        public string Serie {get; set;} = string.Empty;
        public string Descripcion {get; set;} = string.Empty;
        public int ModeloId {get; set;}
        public Modelo? Modelo {get; set;}
        public int UbicacionId {get; set;}
        public Ubicacion? Ubicacion {get; set;}
        public int TipoEquipoId {get; set;}
        public TipoEquipo? TipoEquipo {get; set;}
        public int EstadoEquipoId {get; set;}
        public EstadoEquipo? EstadoEquipo {get; set;}
        public bool Activo {get; set;} = true;
        public List<Reparacion> Reparaciones {get; set;} = new List<Reparacion>();
        public List<MantenimientoEquipo> MantenimientosAsociados {get; set;} = new List<MantenimientoEquipo>();
        public List<HistorialEquipo> Historial {get; set;} = new List<HistorialEquipo>();
    }
}