using Microsoft.EntityFrameworkCore;
using RestaurantNeny.Models;

namespace RestaurantNeny.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {

        }


        public DbSet<Producto> Productos { get; set; } = null!;

        public DbSet<Usuario> Usuarios { get; set; } = null!;


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Usuario>()
                .HasData(
                    new Usuario
                    {
                        Id = 1,
                        NombreUsuario = "admin",
                        Password = "123456"
                    }
                );


            base.OnModelCreating(modelBuilder);

        }

    }
}