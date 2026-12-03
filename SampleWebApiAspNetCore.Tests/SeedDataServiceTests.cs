using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SampleWebApiAspNetCore.Repositories;
using SampleWebApiAspNetCore.Services;

namespace SampleWebApiAspNetCore.Tests
{
    public class SeedDataServiceTests : IDisposable
    {
        private readonly SqliteConnection _connection = new("Data Source=:memory:");
        private readonly FoodDbContext _context;

        public SeedDataServiceTests()
        {
            _connection.Open();
            _context = new FoodDbContext(new DbContextOptionsBuilder<FoodDbContext>().UseSqlite(_connection).Options);
            _context.Database.Migrate();
        }

        public void Dispose()
        {
            _context.Dispose();
            _connection.Dispose();
        }

        private static CancellationToken Ct => TestContext.Current.CancellationToken;

        [Fact]
        public async Task InitializeAsync_EmptyDatabase_SeedsFourFoods()
        {
            // Arrange
            var seedDataService = new SeedDataService();

            // Act
            await seedDataService.InitializeAsync(_context, Ct);

            // Assert
            Assert.Equal(4, await _context.FoodItems.CountAsync(Ct));
        }

        [Fact]
        public async Task InitializeAsync_AlreadySeeded_DoesNotAddDuplicates()
        {
            // Arrange
            var seedDataService = new SeedDataService();
            await seedDataService.InitializeAsync(_context, Ct);

            // Act
            await seedDataService.InitializeAsync(_context, Ct);

            // Assert
            Assert.Equal(4, await _context.FoodItems.CountAsync(Ct));
        }
    }
}
