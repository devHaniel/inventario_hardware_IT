using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace monitor_equipos.DTOs.Equipo;

/// <summary>Equipos que se intentarán registrar en una sola petición.</summary>
public sealed record BulkCreateEquiposRequest
{
    [ValidateNever]
    public List<CreateEquipoDto?>? Equipos { get; init; }
}
