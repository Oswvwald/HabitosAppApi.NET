using Microsoft.EntityFrameworkCore;
using AppGestorHabitos.Entidades;

    public class AppDbContext : DbContext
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
    }