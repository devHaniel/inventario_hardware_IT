using monitor_equipos.DTOs.Equipo;

namespace monitor_equipos.Services;

public interface IEquipoRegistrationService
{
    Task<EquipoRegistrationResult> CreateAsync(
        CreateEquipoDto dto,
        CancellationToken cancellationToken);

    Task<BulkCreateEquiposResponse> CreateBulkAsync(
        IReadOnlyList<CreateEquipoDto?>? equipos,
        CancellationToken cancellationToken);
}

public sealed record EquipoRegistrationResult(EquipoDto? Equipo, string? MensajeError);
