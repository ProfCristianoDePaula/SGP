using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SGP.Models;

namespace SGP.Data
{

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { }

        // Incluir todos os DbSet para as entidades do modelo
        public DbSet<Ficha> Fichas { get; set; }
        public DbSet<ItemFicha> ItemFichas { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Tipo> Tipos { get; set; }
        public DbSet<Material> Materiais { get; set; }
        public DbSet<Cor> Cores { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Ficha>().ToTable("Fichas");
            modelBuilder.Entity<ItemFicha>().ToTable("ItemFichas");
            modelBuilder.Entity<Cliente>().ToTable("Clientes");
            modelBuilder.Entity<Tipo>().ToTable("Tipos");
            modelBuilder.Entity<Material>().ToTable("Materiais");
            modelBuilder.Entity<Cor>().ToTable("Cores");
        }
    }
}
