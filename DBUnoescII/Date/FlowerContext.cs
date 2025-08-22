using DBUnoescII.Models;
using DBUnoescII.Models;
using Microsoft.EntityFrameworkCore;

namespace DBUnoescII.Data
{
    public class FlowerContext : DbContext
    {
        public FlowerContext(DbContextOptions<FlowerContext> options) : base(options)
        { }

        public DbSet<Clients> Client { get; set; }
        public DbSet<Flower> Flowers { get; set; }
        public DbSet<FlowerClients> FlowerClients { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Clients>().ToTable("Client");
            modelBuilder.Entity<Flower>().ToTable("Flower");
        }

    }
}
