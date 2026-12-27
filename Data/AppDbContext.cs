using Microsoft.EntityFrameworkCore;
using monitor_equipos.Models;

namespace monitor_equipos.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<EstadoEquipo> EstadoEquipos {get; set;} = null!;
        public DbSet<TipoEquipo> TipoEquipos {get; set;} = null!;
        public DbSet<Marca> Marcas {get; set;} = null!;
        public DbSet<Modelo> Modelos {get; set;} = null!;
        public DbSet<Ubicacion> Ubicaciones {get; set;} = null!;
        public DbSet<Equipo> Equipos {get; set;} = null!;
        public DbSet<Reparacion> Reparaciones {get; set;} = null!;
        public DbSet<Mantenimiento> Mantenimientos {get; set;} = null!;
        public DbSet<MantenimientoEquipo> MantenimientoEquipos {get; set;} = null!;
        public DbSet<HistorialEquipo> HistorialEquipos {get; set;} = null!;
 
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Equipo>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Codigo).IsUnique();

                entity.HasOne(e => e.Modelo)
                    .WithMany()
                    .HasForeignKey(e => e.ModeloId)
                    .IsRequired();

                entity.HasOne(e => e.Ubicacion)
                    .WithMany(u => u.Equipos)
                    .HasForeignKey(e => e.UbicacionId)
                    .IsRequired();

                entity.HasOne(e => e.TipoEquipo)
                    .WithMany(t => t.Equipos)
                    .HasForeignKey(e => e.TipoEquipoId)
                    .IsRequired();

                entity.HasOne(e => e.EstadoEquipo)
                    .WithMany(s => s.Equipos)
                    .HasForeignKey(e => e.EstadoEquipoId)
                    .IsRequired();
            });

            modelBuilder.Entity<EstadoEquipo>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Codigo).IsUnique();
            });

            modelBuilder.Entity<Marca>(entity =>
            {
                entity.HasKey(e => e.Id);
            });

            modelBuilder.Entity<Modelo>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.HasOne(e => e.Marca)
                    .WithMany(m => m.Modelos)
                    .HasForeignKey(e => e.MarcaId)
                    .IsRequired();
            });

            modelBuilder.Entity<TipoEquipo>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Codigo).IsUnique();
            });

            modelBuilder.Entity<Ubicacion>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Codigo).IsUnique();
            });

            modelBuilder.Entity<Reparacion>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Codigo).IsUnique();
                entity.Property(e => e.Costo).HasPrecision(18, 2);

                entity.HasOne(e => e.Equipo)
                    .WithMany(e => e.Reparaciones)
                    .HasForeignKey(e => e.EquipoId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
            });

            modelBuilder.Entity<Mantenimiento>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Descripcion).HasMaxLength(500);
                entity.Property(e => e.Estado).HasMaxLength(50);
                entity.Property(e => e.Prioridad).HasMaxLength(30);
                entity.Property(e => e.Costo).HasPrecision(18, 2);
                entity.Property(e => e.Observaciones).HasMaxLength(2000);
                entity.Property(e => e.Tipo).HasMaxLength(20);
            });

            modelBuilder.Entity<MantenimientoEquipo>(entity =>
            {
                entity.HasKey(e => new { e.MantenimientoId, e.EquipoId });

                entity.HasOne(e => e.Mantenimiento)
                    .WithMany(m => m.Equipos)
                    .HasForeignKey(e => e.MantenimientoId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                entity.HasOne(e => e.Equipo)
                    .WithMany(e => e.MantenimientosAsociados)
                    .HasForeignKey(e => e.EquipoId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
            });

            modelBuilder.Entity<HistorialEquipo>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TipoEvento).HasMaxLength(50);

                entity.HasOne(e => e.Equipo)
                    .WithMany(e => e.Historial)
                    .HasForeignKey(e => e.EquipoId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
            });
        }
    }
}