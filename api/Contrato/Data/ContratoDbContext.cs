
using Microsoft.EntityFrameworkCore;
using Contrato.Models;

namespace Contrato.Data
{
    public class ContratoDbContext : DbContext
    {
        public ContratoDbContext( DbContextOptions<ContratoDbContext> opciones):base(opciones) { }
        public DbSet<Contratos> Contratos{ get; set;  }
        public DbSet<Usuario> Usuarios { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Contratos>().Property(c => c.Monto).HasPrecision(18, 2);
        }

    }
}
