using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace SampleWebApiAspNetCore.Tests
{
    public class FoodsControllerTests : IDisposable
    {
        private const string FoodsUrl = "/api/v1/foods";

        private readonly FoodApiFactory _factory = new();
        private readonly HttpClient _client;

        public FoodsControllerTests()
        {
            _client = _factory.CreateClient();
        }

        public void Dispose()
        {
            _client.Dispose();
            _factory.Dispose();
        }

        private static CancellationToken Ct => TestContext.Current.CancellationToken;

        private async Task<JsonNode> ReadJsonAsync(HttpResponseMessage response)
        {
            var body = await response.Content.ReadAsStringAsync(Ct);
            return JsonNode.Parse(body)!;
        }

        private static StringContent JsonPatch(string patch) =>
            new(patch, Encoding.UTF8, "application/json-patch+json");

        private static string[] Rels(JsonNode? links) =>
            links!.AsArray().Select(l => l!["rel"]!.GetValue<string>()).ToArray();

        [Fact]
        public async Task GetAllFoods_ReturnsSeededFoodsSortedByNameWithLinks()
        {
            // Arrange
            var url = FoodsUrl;

            // Act
            var response = await _client.GetAsync(url, Ct);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var json = await ReadJsonAsync(response);
            var names = json["value"]!.AsArray().Select(f => f!["name"]!.GetValue<string>());
            Assert.Equal(["Hamburger", "Lasagne", "Pizza", "Spaghetti"], names);
            Assert.Equal(["self", "delete", "create_food", "update_food", "patch_food"], Rels(json["value"]![0]!["links"]));
            Assert.Equal(["self", "first", "last", "create"], Rels(json["links"]));
        }

        [Fact]
        public async Task GetAllFoods_WithPaging_SetsPaginationHeaderAndNextLink()
        {
            // Arrange
            var url = $"{FoodsUrl}?pagecount=3&page=1";

            // Act
            var response = await _client.GetAsync(url, Ct);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var pagination = JsonNode.Parse(response.Headers.GetValues("X-Pagination").Single())!;
            Assert.Equal(4, pagination["totalCount"]!.GetValue<int>());
            Assert.Equal(2, pagination["totalPages"]!.GetValue<int>());
            var json = await ReadJsonAsync(response);
            Assert.Equal(3, json["value"]!.AsArray().Count);
            Assert.Contains("next", Rels(json["links"]));
            Assert.DoesNotContain("previous", Rels(json["links"]));
        }

        [Fact]
        public async Task GetAllFoods_WithQuery_PaginatesOnFilteredCountAndKeepsQueryInLinks()
        {
            // Arrange
            var url = $"{FoodsUrl}?query=1200";

            // Act
            var response = await _client.GetAsync(url, Ct);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var pagination = JsonNode.Parse(response.Headers.GetValues("X-Pagination").Single())!;
            Assert.Equal(1, pagination["totalCount"]!.GetValue<int>());
            var json = await ReadJsonAsync(response);
            Assert.Equal("Spaghetti", json["value"]![0]!["name"]!.GetValue<string>());
            var selfLink = json["links"]![0]!["href"]!.GetValue<string>();
            Assert.Contains("query=1200", selfLink);
        }

        [Fact]
        public async Task GetAllFoods_OrderByCaloriesDesc_ReturnsHighestFirst()
        {
            // Arrange
            var url = $"{FoodsUrl}?orderby=calories%20desc";

            // Act
            var response = await _client.GetAsync(url, Ct);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var json = await ReadJsonAsync(response);
            var calories = json["value"]!.AsArray().Select(f => f!["calories"]!.GetValue<int>());
            Assert.Equal([1300, 1200, 1100, 1000], calories);
        }

        [Theory]
        [InlineData("orderby=unknown")]
        [InlineData("orderby=Name.GetType()")]
        [InlineData("page=0")]
        [InlineData("pagecount=0")]
        public async Task GetAllFoods_WithInvalidQueryParameters_ReturnsBadRequest(string queryString)
        {
            // Arrange
            var url = $"{FoodsUrl}?{queryString}";

            // Act
            var response = await _client.GetAsync(url, Ct);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task GetSingleFood_ExistingId_ReturnsFood()
        {
            // Arrange
            var url = $"{FoodsUrl}/1";

            // Act
            var response = await _client.GetAsync(url, Ct);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var json = await ReadJsonAsync(response);
            Assert.Equal("Lasagne", json["name"]!.GetValue<string>());
            Assert.EndsWith("/api/v1/foods/1", json["links"]![0]!["href"]!.GetValue<string>());
        }

        [Fact]
        public async Task GetSingleFood_UnknownId_ReturnsNotFound()
        {
            // Arrange
            var url = $"{FoodsUrl}/999";

            // Act
            var response = await _client.GetAsync(url, Ct);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task AddFood_ValidFood_ReturnsCreatedWithLocationAndCreatedDate()
        {
            // Arrange
            var food = new { name = "Soup", type = "Starter", calories = 200 };

            // Act
            var response = await _client.PostAsJsonAsync(FoodsUrl, food, Ct);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            Assert.EndsWith("/api/v1/foods/5", response.Headers.Location!.ToString());
            var json = await ReadJsonAsync(response);
            Assert.Equal("Soup", json["name"]!.GetValue<string>());
            Assert.NotEqual(default, json["created"]!.GetValue<DateTime>());
        }

        [Theory]
        [InlineData("{\"type\":\"Main\",\"calories\":100}")]
        [InlineData("{\"name\":\"Soup\",\"type\":\"Starter\",\"calories\":-1}")]
        [InlineData("{\"name\":\"Soup\",\"calories\":100}")]
        [InlineData("{\"name\":\"Soup\",\"type\":\"Snack\",\"calories\":100}")]
        public async Task AddFood_InvalidFood_ReturnsBadRequest(string body)
        {
            // Arrange
            var content = new StringContent(body, Encoding.UTF8, "application/json");

            // Act
            var response = await _client.PostAsync(FoodsUrl, content, Ct);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task UpdateFood_WithoutCreated_KeepsOriginalCreatedDate()
        {
            // Arrange
            var original = await ReadJsonAsync(await _client.GetAsync($"{FoodsUrl}/1", Ct));
            var update = new { name = "Lasagne 2", type = "Main", calories = 900 };

            // Act
            var response = await _client.PutAsJsonAsync($"{FoodsUrl}/1", update, Ct);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var json = await ReadJsonAsync(response);
            Assert.Equal("Lasagne 2", json["name"]!.GetValue<string>());
            Assert.Equal(original["created"]!.GetValue<DateTime>(), json["created"]!.GetValue<DateTime>());
        }

        [Fact]
        public async Task UpdateFood_UnknownId_ReturnsNotFound()
        {
            // Arrange
            var update = new { name = "Ghost", type = "Main", calories = 1 };

            // Act
            var response = await _client.PutAsJsonAsync($"{FoodsUrl}/999", update, Ct);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task PartiallyUpdateFood_ValidPatch_UpdatesField()
        {
            // Arrange
            var patch = JsonPatch("[{\"op\":\"replace\",\"path\":\"/calories\",\"value\":5}]");

            // Act
            var response = await _client.PatchAsync($"{FoodsUrl}/1", patch, Ct);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var json = await ReadJsonAsync(response);
            Assert.Equal(5, json["calories"]!.GetValue<int>());
            Assert.Equal("Lasagne", json["name"]!.GetValue<string>());
        }

        [Fact]
        public async Task PartiallyUpdateFood_ReplaceType_UpdatesCourse()
        {
            // Arrange
            var patch = JsonPatch("[{\"op\":\"replace\",\"path\":\"/type\",\"value\":\"Dessert\"}]");

            // Act
            var response = await _client.PatchAsync($"{FoodsUrl}/1", patch, Ct);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var json = await ReadJsonAsync(response);
            Assert.Equal("Dessert", json["type"]!.GetValue<string>());
        }

        [Theory]
        [InlineData("[{\"op\":\"remove\",\"path\":\"/name\"}]")]
        [InlineData("[{\"op\":\"replace\",\"path\":\"/doesNotExist\",\"value\":1}]")]
        public async Task PartiallyUpdateFood_InvalidPatch_ReturnsBadRequest(string patch)
        {
            // Arrange
            var content = JsonPatch(patch);

            // Act
            var response = await _client.PatchAsync($"{FoodsUrl}/1", content, Ct);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task PartiallyUpdateFood_PlainJsonContentType_ReturnsUnsupportedMediaType()
        {
            // Arrange
            var content = new StringContent("[{\"op\":\"replace\",\"path\":\"/calories\",\"value\":5}]", Encoding.UTF8, "application/json");

            // Act
            var response = await _client.PatchAsync($"{FoodsUrl}/1", content, Ct);

            // Assert
            Assert.Equal(HttpStatusCode.UnsupportedMediaType, response.StatusCode);
        }

        [Fact]
        public async Task RemoveFood_ExistingId_ReturnsNoContentAndFoodIsGone()
        {
            // Arrange
            var url = $"{FoodsUrl}/2";

            // Act
            var response = await _client.DeleteAsync(url, Ct);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
            var getAfterDelete = await _client.GetAsync(url, Ct);
            Assert.Equal(HttpStatusCode.NotFound, getAfterDelete.StatusCode);
        }

        [Fact]
        public async Task GetRandomMeal_ReturnsOneFoodPerCourse()
        {
            // Arrange
            var url = $"{FoodsUrl}/getrandommeal";

            // Act
            var response = await _client.GetAsync(url, Ct);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var json = await ReadJsonAsync(response);
            var types = json["value"]!.AsArray().Select(f => f!["type"]!.GetValue<string>());
            Assert.Equal(["Starter", "Main", "Dessert"], types);
        }

        [Fact]
        public async Task GetRandomMeal_CourseWithoutFood_IsSkipped()
        {
            // Arrange
            await _client.DeleteAsync($"{FoodsUrl}/2", Ct); // Hamburger is the only Main

            // Act
            var response = await _client.GetAsync($"{FoodsUrl}/getrandommeal", Ct);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var json = await ReadJsonAsync(response);
            var types = json["value"]!.AsArray().Select(f => f!["type"]!.GetValue<string>());
            Assert.Equal(["Starter", "Dessert"], types);
        }
    }
}
