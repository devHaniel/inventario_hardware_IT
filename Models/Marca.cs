using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace monitor_equipos.Models
{
    public class Marca
    {
        public int Id {get; set;}
        public string Nombre {get; set;} = string.Empty;

        public List<Modelo> Modelos {get; set;} = new List<Modelo>();
    }
}