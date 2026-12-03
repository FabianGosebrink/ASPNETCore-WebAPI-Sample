using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SampleWebApiAspNetCore.Repositories;

namespace SampleWebApiAspNetCore.Tests
{
    /// <summary>
    /// Hosts the API in memory with its own in-memory database, so tests don't share state.
    /// The app seeds four foods on startup: Lasagne (Starter, 1000), Hamburger (Main, 1100),
    /// Spaghetti (Dessert, 1200) and Pizza (Starter, 1300).
    /// </summary>
    public class FoodApiFactory : WebApplicationFactory<Program>
    {
        private readonly string _databaseName = $"FoodDatabase-{Guid.NewGuid()}";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");

            builder.ConfigureServices(services =>
            {
                services.RemoveAll<DbContextOptions<FoodDbContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<FoodDbContext>>();
                services.AddDbContext<FoodDbContext>(options => options.UseInMemoryDatabase(_databaseName));
            });
        }
    }
}
