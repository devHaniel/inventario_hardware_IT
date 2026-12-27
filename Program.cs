using Microsoft.EntityFrameworkCore;
using monitor_equipos.Data;
using Microsoft.OpenApi;
using monitor_equipos.Models;
using monitor_equipos.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });
});


builder.Services.AddDbContext<AppDbContext>(
    options => options.UseNpgsql(connectionString)
);
builder.Services.AddScoped<IEquipoRegistrationService, EquipoRegistrationService>();
builder.Services.AddOptions<BulkEquipoOptions>()
    .Bind(builder.Configuration.GetSection(BulkEquipoOptions.SectionName))
    .Validate(options => options.MaxRecordsPerRequest > 0,
        "BulkEquipos:MaxRecordsPerRequest debe ser mayor que cero.")
    .ValidateOnStart();

// CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
       policy
        .WithOrigins("dominios", "http://localhost:5173")
        .AllowAnyHeader()
        .AllowAnyMethod();

    });
});

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var estados = await dbContext.EstadoEquipos.ToListAsync();
    var estadoReparacion = estados.FirstOrDefault(estado =>
        estado.Nombre.Contains("repar", StringComparison.OrdinalIgnoreCase));
    var estadoSinAsignar = estados.FirstOrDefault(estado =>
        estado.Nombre.Contains("sin asignar", StringComparison.OrdinalIgnoreCase));
    var nuevosEstados = new List<EstadoEquipo>();

    if (estadoReparacion == null)
    {
        estadoReparacion = new EstadoEquipo
        {
            Codigo = $"TMP-{Guid.NewGuid():N}",
            Nombre = "En reparación"
        };
        nuevosEstados.Add(estadoReparacion);
    }

    if (estadoSinAsignar == null)
    {
        estadoSinAsignar = new EstadoEquipo
        {
            Codigo = $"TMP-{Guid.NewGuid():N}",
            Nombre = "Sin asignar"
        };
        nuevosEstados.Add(estadoSinAsignar);
    }

    if (nuevosEstados.Count > 0 ||
        estadoReparacion.Codigo != $"EST-{estadoReparacion.Id}" ||
        estadoSinAsignar.Codigo != $"EST-{estadoSinAsignar.Id}")
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        if (nuevosEstados.Count > 0)
        {
            dbContext.EstadoEquipos.AddRange(nuevosEstados);
            await dbContext.SaveChangesAsync();
        }

        var estadosCanonicos = new[] { estadoReparacion, estadoSinAsignar };
        var codigosCanonicos = estadosCanonicos
            .ToDictionary(estado => estado.Id, estado => $"EST-{estado.Id}");
        var codigosOcupados = await dbContext.EstadoEquipos
            .AsNoTracking()
            .Where(estado =>
                codigosCanonicos.Values.Contains(estado.Codigo) &&
                !codigosCanonicos.Keys.Contains(estado.Id))
            .Select(estado => estado.Codigo)
            .ToListAsync();

        if (codigosOcupados.Count > 0)
        {
            throw new InvalidOperationException(
                $"No se pudieron asignar los códigos de estado: {string.Join(", ", codigosOcupados)}.");
        }

        foreach (var estado in estadosCanonicos)
        {
            estado.Codigo = codigosCanonicos[estado.Id];
        }

        await dbContext.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors();

app.UseAuthorization();

app.MapControllers();

app.Run();
