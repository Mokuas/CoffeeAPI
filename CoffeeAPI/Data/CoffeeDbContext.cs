using Microsoft.EntityFrameworkCore;

namespace CoffeeAPI.Data
{
    public class CoffeeDbContext(DbContextOptions<CoffeeDbContext> options) : DbContext(options)
    {
        public DbSet<Coffee> Coffees => Set<Coffee>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Coffee>().HasData(
                new Coffee
                {
                    id = 1,
                    Brand = "Starbucks",
                    Made = "Colombia",
                    Caffeine = "High",
                    Amount = "250ml"
                },
            new Coffee
            {
                id = 2,
                Brand = "Lavazza",
                Made = "Italy",
                Caffeine = "Medium",
                Amount = "200ml"
            },

            new Coffee
            {
                id = 3,
                Brand = "Nescafe",
                Made = "Brazil",
                Caffeine = "Low",
                Amount = "180ml"
            }
                );
        }
    }
}
