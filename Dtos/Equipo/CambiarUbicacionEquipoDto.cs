using System.ComponentModel.DataAnnotations;

namespace monitor_equipos.DTOs.Equipo;

public class CambiarUbicacionEquipoDto
{
    [Range(1, int.MaxValue)]
    public int UbicacionId { get; set; }
}
