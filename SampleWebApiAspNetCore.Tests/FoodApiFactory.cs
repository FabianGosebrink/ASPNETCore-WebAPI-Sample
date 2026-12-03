using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SampleWebApiAspNetCore.Repositories;

namespace SampleWebApiAspNetCore.Tests
{
    /// <summary>
    /// Hosts the API in memory against its own in-memory SQLite database, so tests don't share state
    /// but still run the real migrations and SQL translation.
    /// The app seeds four foods on startup: Lasagne (Starter, 1000), Hamburger (Main, 1100),
    /// Spaghetti (Dessert, 1200) and Pizza (Starter, 1300).
    /// </summary>
    public class FoodApiFactory : WebApplicationFactory<Program>
    {
        // An in-memory SQLite database lives as long as its connection is open.
        private readonly SqliteConnection _connection = new("Data Source=:memory:");

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            _connection.Open();

            builder.UseEnvironment("Development");

            builder.ConfigureServices(services =>
            {
                services.RemoveAll<DbContextOptions<FoodDbContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<FoodDbContext>>();
                services.AddDbContext<FoodDbContext>(options => options.UseSqlite(_connection));
            });
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            if (disposing)
            {
                _connection.Dispose();
            }
        }
    }
}
