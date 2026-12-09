using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace monitor_equipos.Models
{
    public class Ubicacion
    {
        public int Id {get; set;}
        public string Codigo {get; set;} = string.Empty;
        public string Piso {get; set;} = string.Empty;
        public string Salon {get; set;} = string.Empty;
        public string UbicacionFisica {get; set;} = string.Empty;
        public string Descripcion {get; set;} = string.Empty;

        public List<Equipo> Equipos {get; set;} = new List<Equipo>();
    }
}