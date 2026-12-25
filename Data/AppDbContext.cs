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