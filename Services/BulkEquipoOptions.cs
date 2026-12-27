namespace monitor_equipos.Services;

public sealed class BulkEquipoOptions
{
    public const string SectionName = "BulkEquipos";

    public int MaxRecordsPerRequest { get; set; } = 100;
}
