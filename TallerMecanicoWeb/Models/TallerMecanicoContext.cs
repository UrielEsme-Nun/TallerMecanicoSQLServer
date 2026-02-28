using Microsoft.EntityFrameworkCore;

namespace TallerMecanicoWeb.Models
{
    public class TallerMecanicoContext : DbContext
    {
        public TallerMecanicoContext(DbContextOptions<TallerMecanicoContext> options)
            : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Vehiculo> Vehiculos { get; set; }
        public DbSet<Mecanico> Mecanicos { get; set; }
        public DbSet<Servicio> Servicios { get; set; }
        public DbSet<OrdenServicio> OrdenesServicio { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OrdenServicio>()
                .HasKey(o => o.Folio);

            modelBuilder.Entity<OrdenServicio>()
                .Property(o => o.Folio)
                .ValueGeneratedOnAdd(); // 👉 EF sabe que SQL genera el folio
        }
    }
}
