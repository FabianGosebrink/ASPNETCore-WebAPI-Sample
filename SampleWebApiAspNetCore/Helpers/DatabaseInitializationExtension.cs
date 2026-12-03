using Microsoft.EntityFrameworkCore;
using SampleWebApiAspNetCore.Repositories;
using SampleWebApiAspNetCore.Services;

namespace SampleWebApiAspNetCore.Helpers
{
    public static class DatabaseInitializationExtension
    {
        /// <summary>
        /// Applies pending EF Core migrations and seeds sample data into an empty database.
        /// Migrating on startup keeps the sample self-contained; production apps usually
        /// apply migrations in a deployment step instead.
        /// </summary>
        public static async Task InitializeDatabaseAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<FoodDbContext>();
            var seedDataService = scope.ServiceProvider.GetRequiredService<ISeedDataService>();

            await dbContext.Database.MigrateAsync();
            await seedDataService.InitializeAsync(dbContext);
        }
    }
}
