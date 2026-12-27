using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using monitor_equipos.Data;
using monitor_equipos.DTOs.Equipo;
using monitor_equipos.Models;

namespace monitor_equipos.Services;

public sealed class EquipoRegistrationService : IEquipoRegistrationService
{
    private const string CodigoPrefix = "EQU-";
    private readonly AppDbContext _context;
    private readonly ILogger<EquipoRegistrationService> _logger;
    private readonly int _maxRecordsPerRequest;

    public EquipoRegistrationService(
        AppDbContext context,
        ILogger<EquipoRegistrationService> logger,
        IOptions<BulkEquipoOptions> options)
    {
        _context = context;
        _logger = logger;
        _maxRecordsPerRequest = options.Value.MaxRecordsPerRequest;
    }

    public async Task<EquipoRegistrationResult> CreateAsync(
        CreateEquipoDto dto,
        CancellationToken cancellationToken)
    {
        var result = await CreateBulkAsync([dto], cancellationToken);
        var row = result.Resultados[0];

        if (row.EquipoId == null)
        {
            return new EquipoRegistrationResult(null, row.MensajeError ?? result.Mensaje);
        }

        return new EquipoRegistrationResult(new EquipoDto
        {
            Id = row.EquipoId.Value,
            Codigo = row.CodigoEquipo!,
            Nombre = dto.Nombre,
            Serie = dto.Serie,
            Descripcion = dto.Descripcion,
            ModeloId = dto.ModeloId,
            UbicacionId = dto.UbicacionId,
            TipoEquipoId = dto.TipoEquipoId,
            EstadoEquipoId = dto.EstadoEquipoId,
            Activo = dto.Activo
        }, null);
    }

    public async Task<BulkCreateEquiposResponse> CreateBulkAsync(
        IReadOnlyList<CreateEquipoDto?>? equipos,
        CancellationToken cancellationToken)
    {
        if (equipos == null || equipos.Count == 0)
        {
            return new BulkCreateEquiposResponse(
                0,
                0,
                0,
                Array.Empty<BulkCreateEquipoRowResponse>(),
                "La colección de equipos no puede estar vacía.");
        }

        if (equipos.Count > _maxRecordsPerRequest)
        {
            var rejectedRows = equipos
                .Select((_, index) => Rechazada(
                    index + 1,
                    null,
                    $"El máximo permitido por petición es {_maxRecordsPerRequest} equipos."))
                .ToList();

            return CrearRespuesta(rejectedRows, "Se superó el límite de registros por petición.");
        }

        var resultados = new BulkCreateEquipoRowResponse?[equipos.Count];
        var candidatos = new List<(int RowIndex, CreateEquipoDto Dto)>();

        for (var index = 0; index < equipos.Count; index++)
        {
            var dto = equipos[index];
            if (dto == null)
            {
                resultados[index] = Rechazada(index + 1, null, "La fila no contiene un equipo.");
                continue;
            }

            var errores = ValidarDto(dto);
            if (errores.Count > 0)
            {
                resultados[index] = Rechazada(index + 1, null, string.Join(" ", errores));
                continue;
            }

            candidatos.Add((index, dto));
        }

        if (candidatos.Count == 0)
        {
            return CrearRespuesta(resultados);
        }

        var modeloIds = candidatos.Select(c => c.Dto.ModeloId).Distinct().ToArray();
        var ubicacionIds = candidatos.Select(c => c.Dto.UbicacionId).Distinct().ToArray();
        var tipoEquipoIds = candidatos.Select(c => c.Dto.TipoEquipoId).Distinct().ToArray();
        var estadoEquipoIds = candidatos.Select(c => c.Dto.EstadoEquipoId).Distinct().ToArray();

        var modelosExistentes = await _context.Modelos
            .AsNoTracking()
            .Where(m => modeloIds.Contains(m.Id))
            .Select(m => m.Id)
            .ToHashSetAsync(cancellationToken);
        var ubicacionesExistentes = await _context.Ubicaciones
            .AsNoTracking()
            .Where(u => ubicacionIds.Contains(u.Id))
            .Select(u => u.Id)
            .ToHashSetAsync(cancellationToken);
        var tiposExistentes = await _context.TipoEquipos
            .AsNoTracking()
            .Where(t => tipoEquipoIds.Contains(t.Id))
            .Select(t => t.Id)
            .ToHashSetAsync(cancellationToken);
        var estadosExistentes = await _context.EstadoEquipos
            .AsNoTracking()
            .Where(e => estadoEquipoIds.Contains(e.Id))
            .Select(e => e.Id)
            .ToHashSetAsync(cancellationToken);

        candidatos = candidatos
            .Where(c =>
            {
                var errores = ValidarReferencias(
                    c.Dto,
                    modelosExistentes,
                    ubicacionesExistentes,
                    tiposExistentes,
                    estadosExistentes);
                if (errores.Count == 0)
                {
                    return true;
                }

                resultados[c.RowIndex] = Rechazada(c.RowIndex + 1, null, string.Join(" ", errores));
                return false;
            })
            .ToList();

        if (candidatos.Count == 0)
        {
            return CrearRespuesta(resultados);
        }

        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        var ids = await _context.Database
            .SqlQueryRaw<long>(
                """
                SELECT nextval(pg_get_serial_sequence('"Equipos"', 'Id')) AS "Value"
                FROM generate_series(1, {0})
                """,
                candidatos.Count)
            .ToListAsync(cancellationToken);

        if (ids.Count != candidatos.Count)
        {
            throw new InvalidOperationException("La base de datos no reservó un ID por cada equipo válido.");
        }

        var asignados = candidatos
            .Select((candidato, index) => new
            {
                candidato.RowIndex,
                candidato.Dto,
                Id = checked((int)ids[index]),
                Codigo = $"{CodigoPrefix}{ids[index]}"
            })
            .ToList();

        var codigosSolicitados = asignados
            .Select(a => a.Codigo.ToUpperInvariant())
            .ToArray();
        var codigosExistentes = await _context.Equipos
            .AsNoTracking()
            .Where(e => codigosSolicitados.Contains(e.Codigo.ToUpper()))
            .Select(e => e.Codigo.ToUpper())
            .ToHashSetAsync(cancellationToken);

        var codigosDuplicadosEnPeticion = asignados
            .GroupBy(a => a.Codigo, StringComparer.OrdinalIgnoreCase)
            .Where(grupo => grupo.Count() > 1)
            .Select(grupo => grupo.Key)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var aceptados = asignados
            .Where(asignado =>
            {
                var codigoExiste = codigosExistentes.Contains(asignado.Codigo.ToUpperInvariant());
                var codigoDuplicado = codigosDuplicadosEnPeticion.Contains(asignado.Codigo);
                if (!codigoExiste && !codigoDuplicado)
                {
                    return true;
                }

                var mensaje = codigoExiste
                    ? $"El código {asignado.Codigo} ya existe en la base de datos."
                    : $"El código {asignado.Codigo} está duplicado en la petición.";
                resultados[asignado.RowIndex] = Rechazada(
                    asignado.RowIndex + 1,
                    asignado.Codigo,
                    mensaje);
                return false;
            })
            .ToList();

        if (aceptados.Count > 0)
        {
            var aceptadosPorId = aceptados.ToDictionary(a => a.Id);
            var nuevasEntidades = aceptados
                .Select(a => new Equipo
                {
                    Id = a.Id,
                    Codigo = a.Codigo,
                    Nombre = a.Dto.Nombre,
                    Serie = a.Dto.Serie,
                    Descripcion = a.Dto.Descripcion,
                    ModeloId = a.Dto.ModeloId,
                    UbicacionId = a.Dto.UbicacionId,
                    TipoEquipoId = a.Dto.TipoEquipoId,
                    EstadoEquipoId = a.Dto.EstadoEquipoId,
                    Activo = a.Dto.Activo
                })
                .ToList();

            await _context.Equipos.AddRangeAsync(nuevasEntidades, cancellationToken);
            _context.HistorialEquipos.AddRange(nuevasEntidades.Select(e => new HistorialEquipo
            {
                EquipoId = e.Id,
                TipoEvento = "Creacion",
                Descripcion = $"Se registro el equipo {e.Codigo}.",
                UbicacionNuevaId = e.UbicacionId,
                EstadoNuevoId = e.EstadoEquipoId
            }));

            await _context.SaveChangesAsync(cancellationToken);

            foreach (var equipo in nuevasEntidades)
            {
                var asignado = aceptadosPorId[equipo.Id];
                resultados[asignado.RowIndex] = new BulkCreateEquipoRowResponse(
                    asignado.RowIndex + 1,
                    equipo.Id,
                    equipo.Codigo,
                    "Registrado",
                    null);
            }
        }

        await transaction.CommitAsync(cancellationToken);
        return CrearRespuesta(resultados);
    }

    private static List<string> ValidarDto(CreateEquipoDto dto)
    {
        var errores = new List<ValidationResult>();
        Validator.TryValidateObject(dto, new ValidationContext(dto), errores, true);

        var mensajes = errores
            .Select(error => error.ErrorMessage)
            .Where(message => !string.IsNullOrWhiteSpace(message))
            .Cast<string>()
            .ToList();

        if (dto.Nombre is { Length: > 0 } && string.IsNullOrWhiteSpace(dto.Nombre))
        {
            mensajes.Add("El nombre es obligatorio.");
        }

        if (dto.Serie is { Length: > 0 } && string.IsNullOrWhiteSpace(dto.Serie))
        {
            mensajes.Add("La serie es obligatoria.");
        }

        if (dto.Descripcion is { Length: > 0 } && string.IsNullOrWhiteSpace(dto.Descripcion))
        {
            mensajes.Add("La descripción es obligatoria.");
        }

        return mensajes.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    private static List<string> ValidarReferencias(
        CreateEquipoDto dto,
        HashSet<int> modelosExistentes,
        HashSet<int> ubicacionesExistentes,
        HashSet<int> tiposExistentes,
        HashSet<int> estadosExistentes)
    {
        var errores = new List<string>();
        if (!modelosExistentes.Contains(dto.ModeloId))
        {
            errores.Add($"El modelo con ID {dto.ModeloId} no existe.");
        }

        if (!ubicacionesExistentes.Contains(dto.UbicacionId))
        {
            errores.Add($"La ubicación con ID {dto.UbicacionId} no existe.");
        }

        if (!tiposExistentes.Contains(dto.TipoEquipoId))
        {
            errores.Add($"El tipo de equipo con ID {dto.TipoEquipoId} no existe.");
        }

        if (!estadosExistentes.Contains(dto.EstadoEquipoId))
        {
            errores.Add($"El estado de equipo con ID {dto.EstadoEquipoId} no existe.");
        }

        return errores;
    }

    private static BulkCreateEquiposResponse CrearRespuesta(
        IReadOnlyList<BulkCreateEquipoRowResponse?> resultados,
        string? mensaje = null)
    {
        var filas = resultados
            .Select((resultado, index) => resultado ?? Rechazada(
                index + 1,
                null,
                "La fila no pudo procesarse."))
            .ToList();
        var exitosos = filas.Count(f => f.EstadoRegistro == "Registrado");

        return new BulkCreateEquiposResponse(
            filas.Count,
            exitosos,
            filas.Count - exitosos,
            filas,
            mensaje);
    }

    private static BulkCreateEquipoRowResponse Rechazada(
        int numeroFila,
        string? codigoEquipo,
        string mensajeError)
    {
        return new BulkCreateEquipoRowResponse(
            numeroFila,
            null,
            codigoEquipo,
            "Rechazado",
            mensajeError);
    }
}
