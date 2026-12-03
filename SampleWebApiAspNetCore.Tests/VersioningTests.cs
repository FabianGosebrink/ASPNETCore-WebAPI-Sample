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
        [InlineData("v1", "1.0", "/api/v1/foods")]
        [InlineData("v2", "2.0", "/api/v2/foods")]
        public async Task OpenApiDocument_ContainsVersionInfoAndPaths(string documentName, string expectedVersion, string expectedPath)
        {
            // Arrange
            var url = $"/openapi/{documentName}.json";

            // Act
            var response = await _client.GetAsync(url, Ct);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var json = JsonNode.Parse(await response.Content.ReadAsStringAsync(Ct))!;
            Assert.Equal("Sample API", json["info"]!["title"]!.GetValue<string>());
            Assert.Equal(expectedVersion, json["info"]!["version"]!.GetValue<string>());
            Assert.NotNull(json["paths"]![expectedPath]);
        }

        [Fact]
        public async Task OpenApiDocument_DescribesFoodTypeAsStringEnum()
        {
            // Arrange
            var url = "/openapi/v1.json";

            // Act
            var response = await _client.GetAsync(url, Ct);

            // Assert
            var json = JsonNode.Parse(await response.Content.ReadAsStringAsync(Ct))!;
            var values = json["components"]!["schemas"]!["FoodType"]!["enum"]!.AsArray().Select(v => v!.GetValue<string>());
            Assert.Equal(["Starter", "Main", "Dessert"], values);
        }

        [Fact]
        public async Task OpenApiDocument_V1_DoesNotContainV2Paths()
        {
            // Arrange
            var url = "/openapi/v1.json";

            // Act
            var response = await _client.GetAsync(url, Ct);

            // Assert
            var json = JsonNode.Parse(await response.Content.ReadAsStringAsync(Ct))!;
            Assert.Null(json["paths"]!["/api/v2/foods"]);
        }

        [Theory]
        [InlineData("/scalar/v1")]
        [InlineData("/scalar/v2")]
        public async Task ScalarApiReference_IsServed(string url)
        {
            // Arrange
            var request = new HttpRequestMessage(HttpMethod.Get, url);

            // Act
            var response = await _client.SendAsync(request, Ct);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        }
    }
}
