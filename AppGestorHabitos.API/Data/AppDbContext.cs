using Microsoft.EntityFrameworkCore;
using AppGestorHabitos.Entidades;

namespace AppGestorHabitos.API.Data
{
    public class AppDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<AppGestorHabitos.Entidades.Cliente> Clientes { get; set; } = default!;
        public DbSet<AppGestorHabitos.Entidades.Habito> Habitos { get; set; } = default!;
        public DbSet<AppGestorHabitos.Entidades.RegistroHabito> RegistroHabitos { get; set; } = default!;
        public DbSet<AppGestorHabitos.Entidades.Rol> Roles { get; set; } = default!;
        public DbSet<AppGestorHabitos.Entidades.TipoFrecuenciaHabito> TipoFrecuenciaHabitos { get; set; } = default!;
        public DbSet<AppGestorHabitos.Entidades.FrecuenciaDiaHabito> FrecuenciaDiasHabitos { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Unicidad del Correo del Cliente
            modelBuilder.Entity<Cliente>()
                .HasIndex(c => c.CorreoCliente)
                .IsUnique();

            // 2. Unicidad para Registros de Hábitos (No repetir hábito el mismo día)
            modelBuilder.Entity<RegistroHabito>()
                .HasIndex(r => new { r.IdHabito, r.DiaRegistro })
                .IsUnique();

            // 3. Unicidad para Frecuencia de Días (No repetir el mismo día en un hábito)

            modelBuilder.Entity<FrecuenciaDiaHabito>()
                .HasIndex(f => new { f.IdHabito, f.DiaFrecuencia })
                .IsUnique();

            // 4. Configuración de tipos de datos para Fechas (SQL DATE)
            modelBuilder.Entity<Habito>()
                .Property(h => h.FechaInicioHabito)
                .HasColumnType("date");

            modelBuilder.Entity<RegistroHabito>()
                .Property(r => r.DiaRegistro)
                .HasColumnType("date");

            modelBuilder.Entity<Cliente>()
                .Property(c => c.FechaIngresoCliente)
                .HasColumnType("date");

            // Configuración de eliminaciones en cascada
            modelBuilder.Entity<Habito>()
                .HasMany(h => h.RegistrosHabitos)
                .WithOne(r => r.Habito)
                .HasForeignKey(r => r.IdHabito)
                .OnDelete(DeleteBehavior.Cascade);

            //Datos iniciales 
            modelBuilder.Entity<TipoFrecuenciaHabito>().HasData(
            new TipoFrecuenciaHabito { IdTipoFrecuenciaHabito = 1, NombreFrecuencia = "Diario" },
            new TipoFrecuenciaHabito { IdTipoFrecuenciaHabito = 2, NombreFrecuencia = "Semanal" },
            new TipoFrecuenciaHabito { IdTipoFrecuenciaHabito = 3, NombreFrecuencia = "Personalizado" }
            );
        }
    }
}