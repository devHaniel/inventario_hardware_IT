using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace monitor_equipos.Models
{
    public class Modelo
    {
        public int Id {get; set;}
        public string Nombre {get; set;} = string.Empty;

        public int MarcaId {get; set;}
        public Marca? Marca {get; set;}
    }
}