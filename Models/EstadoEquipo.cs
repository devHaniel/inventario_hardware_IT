using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace monitor_equipos.Models
{
    public class EstadoEquipo
    {
        public int Id {get; set;}
        public string Codigo {get; set;} = string.Empty;
        public string Nombre {get; set;} = string.Empty;

        public List<Equipo> Equipos {get; set;} = new List<Equipo>();
    }
}