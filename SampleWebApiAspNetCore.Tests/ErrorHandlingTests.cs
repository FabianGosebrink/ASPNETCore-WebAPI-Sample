using System.Net;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using SampleWebApiAspNetCore.Entities;
using SampleWebApiAspNetCore.Models;
using SampleWebApiAspNetCore.Repositories;

namespace SampleWebApiAspNetCore.Tests
{
    public class ErrorHandlingTests : IDisposable
    {
        private const string ProblemJson = "application/problem+json";

        private readonly FoodApiFactory _factory = new();

        public void Dispose() => _factory.Dispose();

        private static CancellationToken Ct => TestContext.Current.CancellationToken;

        private HttpClient CreateClientWithFailingRepository(string environment)
        {
            return _factory.WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment(environment);
                builder.ConfigureTestServices(services => services.AddScoped<IFoodRepository, FailingFoodRepository>());
            }).CreateClient();
        }

        [Fact]
        public async Task UnknownRoute_ReturnsProblemDetails()
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act
            var response = await client.GetAsync("/api/v1/does-not-exist", Ct);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Equal(ProblemJson, response.Content.Headers.ContentType?.MediaType);
        }

        [Fact]
        public async Task UnknownFood_ReturnsProblemDetails()
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act
            var response = await client.GetAsync("/api/v1/foods/999", Ct);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Equal(ProblemJson, response.Content.Headers.ContentType?.MediaType);
        }

        [Fact]
        public async Task UnhandledException_InDevelopment_ReturnsProblemDetailsWithDetail()
        {
            // Arrange
            var client = CreateClientWithFailingRepository("Development");

            // Act
            var response = await client.GetAsync("/api/v1/foods/1", Ct);

            // Assert
            Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
            Assert.Equal(ProblemJson, response.Content.Headers.ContentType?.MediaType);
            var problem = JsonNode.Parse(await response.Content.ReadAsStringAsync(Ct))!;
            Assert.Equal(500, problem["status"]!.GetValue<int>());
            Assert.Equal(FailingFoodRepository.Message, problem["detail"]!.GetValue<string>());
        }

        [Fact]
        public async Task UnhandledException_InProduction_HidesExceptionDetail()
        {
            // Arrange
            var client = CreateClientWithFailingRepository("Production");

            // Act
            var response = await client.GetAsync("/api/v1/foods/1", Ct);

            // Assert
            Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
            Assert.Equal(ProblemJson, response.Content.Headers.ContentType?.MediaType);
            var body = await response.Content.ReadAsStringAsync(Ct);
            Assert.DoesNotContain(FailingFoodRepository.Message, body);
        }

        private sealed class FailingFoodRepository : IFoodRepository
        {
            public const string Message = "The database is unavailable.";

            private static InvalidOperationException Fail() => new(Message);

            public Task<FoodEntity?> GetSingleAsync(int id, CancellationToken cancellationToken = default) => throw Fail();
            public void Add(FoodEntity item) => throw Fail();
            public void Delete(FoodEntity item) => throw Fail();
            public FoodEntity Update(FoodEntity item) => throw Fail();
            public Task<List<FoodEntity>> GetAllAsync(QueryParameters queryParameters, CancellationToken cancellationToken = default) => throw Fail();
            public Task<List<FoodEntity>> GetRandomMealAsync(CancellationToken cancellationToken = default) => throw Fail();
            public Task<int> CountAsync(QueryParameters queryParameters, CancellationToken cancellationToken = default) => throw Fail();
            public Task SaveAsync(CancellationToken cancellationToken = default) => throw Fail();
        }
    }
}
