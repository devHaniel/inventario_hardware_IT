namespace monitor_equipos.DTOs.Equipo;

/// <summary>Resumen del resultado de un registro masivo de equipos.</summary>
public sealed record BulkCreateEquiposResponse(
    int TotalProcesados,
    int TotalExitosos,
    int TotalRechazados,
    IReadOnlyList<BulkCreateEquipoRowResponse> Resultados,
    string? Mensaje = null);

/// <summary>Resultado del procesamiento de una fila enviada.</summary>
public sealed record BulkCreateEquipoRowResponse(
    int NumeroFila,
    int? EquipoId,
    string? CodigoEquipo,
    string EstadoRegistro,
    string? MensajeError);
