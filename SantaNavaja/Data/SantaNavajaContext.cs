using Microsoft.EntityFrameworkCore;
using SantaNavaja.Models;

namespace SantaNavaja.Data
{
    public class SantaNavajaContext : DbContext
    {
        public SantaNavajaContext(
            DbContextOptions<SantaNavajaContext> options)
            : base(options)
        {
        }

        // Entidades de la base de datos
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Barbero> Barberos { get; set; }
        public DbSet<Servicio> Servicios { get; set; }
        public DbSet<Cita> Citas { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =====================================
            // CONFIGURACIÓN DE CLIENTES
            // =====================================

            modelBuilder.Entity<Cliente>()
                .Property(c => c.FechaRegistro)
                .HasDefaultValueSql("SYSDATETIME()");

            // =====================================
            // CONFIGURACIÓN DE BARBEROS
            // =====================================

            modelBuilder.Entity<Barbero>()
                .Property(b => b.Activo)
                .HasDefaultValue(true);

            // =====================================
            // CONFIGURACIÓN DE SERVICIOS
            // =====================================

            modelBuilder.Entity<Servicio>()
                .Property(s => s.Activo)
                .HasDefaultValue(true);

            modelBuilder.Entity<Servicio>()
                .ToTable("Servicios", tabla =>
                {
                    tabla.HasCheckConstraint(
                        "CK_Servicios_Precio",
                        "[Precio] >= 0");

                    tabla.HasCheckConstraint(
                        "CK_Servicios_Duracion",
                        "[DuracionMinutos] > 0");
                });

            // =====================================
            // CONFIGURACIÓN DE CITAS
            // =====================================

            modelBuilder.Entity<Cita>()
                .Property(c => c.FechaRegistro)
                .HasDefaultValueSql("SYSDATETIME()");

            modelBuilder.Entity<Cita>()
                .Property(c => c.Estado)
                .HasDefaultValue("Pendiente");

            modelBuilder.Entity<Cita>()
                .ToTable("Citas", tabla =>
                {
                    tabla.HasCheckConstraint(
                        "CK_Citas_Estado",
                        "[Estado] IN ('Pendiente', 'Confirmada', " +
                        "'Completada', 'Cancelada')");

                    tabla.HasCheckConstraint(
                        "CK_Citas_Precio",
                        "[PrecioAcordado] >= 0");

                    tabla.HasCheckConstraint(
                        "CK_Citas_Duracion",
                        "[DuracionAcordada] > 0");
                });

            // =====================================
            // RELACIONES ENTRE ENTIDADES
            // =====================================

            // Cliente - Citas
            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Cliente)
                .WithMany(c => c.Citas)
                .HasForeignKey(c => c.IdCliente)
                .HasConstraintName("FK_Citas_Clientes")
                .OnDelete(DeleteBehavior.Restrict);

            // Barbero - Citas
            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Barbero)
                .WithMany(b => b.Citas)
                .HasForeignKey(c => c.IdBarbero)
                .HasConstraintName("FK_Citas_Barberos")
                .OnDelete(DeleteBehavior.Restrict);

            // Servicio - Citas
            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Servicio)
                .WithMany(s => s.Citas)
                .HasForeignKey(c => c.IdServicio)
                .HasConstraintName("FK_Citas_Servicios")
                .OnDelete(DeleteBehavior.Restrict);

            // =====================================
            // ÍNDICE PARA CONSULTAR LA AGENDA
            // =====================================

            modelBuilder.Entity<Cita>()
                .HasIndex(c => new
                {
                    c.IdBarbero,
                    c.FechaHora
                })
                .HasDatabaseName("IX_Citas_Barbero_FechaHora");
        }
    }
}