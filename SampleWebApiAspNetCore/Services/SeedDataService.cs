using Microsoft.EntityFrameworkCore;
using SampleWebApiAspNetCore.Entities;
using SampleWebApiAspNetCore.Repositories;

namespace SampleWebApiAspNetCore.Services
{
    public class SeedDataService : ISeedDataService
    {
        public async Task InitializeAsync(FoodDbContext context, CancellationToken cancellationToken = default)
        {
            // The database file survives restarts, so only seed an empty database.
            if (await context.FoodItems.AnyAsync(cancellationToken))
            {
                return;
            }

            var now = DateTime.UtcNow;

            context.FoodItems.AddRange(
                new FoodEntity { Calories = 1000, Type = "Starter", Name = "Lasagne", Created = now },
                new FoodEntity { Calories = 1100, Type = "Main", Name = "Hamburger", Created = now },
                new FoodEntity { Calories = 1200, Type = "Dessert", Name = "Spaghetti", Created = now },
                new FoodEntity { Calories = 1300, Type = "Starter", Name = "Pizza", Created = now });

            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
