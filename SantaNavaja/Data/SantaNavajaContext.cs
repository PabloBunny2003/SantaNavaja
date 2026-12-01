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
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Barbero> Barberos { get; set; }
        public DbSet<Servicio> Servicios { get; set; }
        public DbSet<Cita> Citas { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Los valores por defecto mantienen coherencia al crear registros desde cualquier parte de la aplicación.
            modelBuilder.Entity<Cliente>()
                .Property(c => c.FechaRegistro)
                .HasDefaultValueSql("SYSDATETIME()");

            modelBuilder.Entity<Barbero>()
                .Property(b => b.Activo)
                .HasDefaultValue(true);

            modelBuilder.Entity<Servicio>()
                .Property(s => s.Activo)
                .HasDefaultValue(true);

            modelBuilder.Entity<Servicio>()
                .ToTable("Servicios", tabla =>
                {
                    // La base de datos también valida estos límites para evitar datos inválidos.
                    tabla.HasCheckConstraint(
                        "CK_Servicios_Precio",
                        "[Precio] >= 0");

                    tabla.HasCheckConstraint(
                        "CK_Servicios_Duracion",
                        "[DuracionMinutos] > 0");
                });

            modelBuilder.Entity<Cita>()
                .Property(c => c.FechaRegistro)
                .HasDefaultValueSql("SYSDATETIME()");

            modelBuilder.Entity<Cita>()
                .Property(c => c.Estado)
                .HasDefaultValue("Pendiente");

            modelBuilder.Entity<Cita>()
                .ToTable("Citas", tabla =>
                {
                    // Solo se permiten estados definidos por el flujo de una cita.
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
            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Cliente)
                .WithMany(c => c.Citas)
                .HasForeignKey(c => c.IdCliente)
                .HasConstraintName("FK_Citas_Clientes")
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Barbero)
                .WithMany(b => b.Citas)
                .HasForeignKey(c => c.IdBarbero)
                .HasConstraintName("FK_Citas_Barberos")
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Servicio)
                .WithMany(s => s.Citas)
                .HasForeignKey(c => c.IdServicio)
                .HasConstraintName("FK_Citas_Servicios")
                .OnDelete(DeleteBehavior.Restrict);

            // Evita búsquedas lentas al consultar la agenda de un barbero.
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