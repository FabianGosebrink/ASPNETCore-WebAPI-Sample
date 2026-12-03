using System.Net;
using System.Text.Json.Nodes;

namespace SampleWebApiAspNetCore.Tests
{
    public class VersioningTests : IClassFixture<FoodApiFactory>
    {
        private readonly HttpClient _client;

        public VersioningTests(FoodApiFactory factory)
        {
            _client = factory.CreateClient();
        }

        private static CancellationToken Ct => TestContext.Current.CancellationToken;

        [Fact]
        public async Task Response_ReportsSupportedApiVersions()
        {
            // Arrange
            var url = "/api/v1/foods";

            // Act
            var response = await _client.GetAsync(url, Ct);

            // Assert
            Assert.Equal("1.0, 2.0", string.Join(", ", response.Headers.GetValues("api-supported-versions")));
        }

        [Fact]
        public async Task V2Foods_ReturnsVersionString()
        {
            // Arrange
            var url = "/api/v2/foods";

            // Act
            var response = await _client.GetAsync(url, Ct);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("2.0", await response.Content.ReadAsStringAsync(Ct));
        }

        [Theory]
        [InlineData("v1", "/api/v1/foods")]
        [InlineData("v2", "/api/v2/foods")]
        public async Task SwaggerDocument_ContainsVersionedPaths(string group, string expectedPath)
        {
            // Arrange
            var url = $"/swagger/{group}/swagger.json";

            // Act
            var response = await _client.GetAsync(url, Ct);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var json = JsonNode.Parse(await response.Content.ReadAsStringAsync(Ct))!;
            Assert.NotNull(json["paths"]![expectedPath]);
        }
    }
}
