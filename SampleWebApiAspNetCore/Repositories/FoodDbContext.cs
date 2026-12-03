using Microsoft.EntityFrameworkCore;
using SampleWebApiAspNetCore.Entities;

namespace SampleWebApiAspNetCore.Repositories;

public class FoodDbContext(DbContextOptions<FoodDbContext> options) : DbContext(options)
{
    public DbSet<FoodEntity> FoodItems { get; set; } = null!;

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<FoodEntity>(food =>
        {
            food.Property(f => f.Name).HasMaxLength(100).IsRequired();
            // Stored as its name so the data stays readable
            food.Property(f => f.Type).HasConversion<string>().HasMaxLength(50);
        });
    }
}
