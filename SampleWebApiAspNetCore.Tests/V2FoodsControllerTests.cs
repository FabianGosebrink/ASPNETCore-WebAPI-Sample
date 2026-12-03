using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Nodes;

namespace SampleWebApiAspNetCore.Tests;

public class V2FoodsControllerTests : IDisposable
{
    private const string FoodsUrl = "/api/v2/foods";

    private readonly FoodApiFactory _factory = new();
    private readonly HttpClient _client;

    public V2FoodsControllerTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<JsonNode> ReadJsonAsync(HttpResponseMessage response) =>
        JsonNode.Parse(await response.Content.ReadAsStringAsync(Ct))!;

    [Fact]
    public async Task GetAllFoods_ReturnsItemsAndPaginationInBody()
    {
        // Arrange
        var url = $"{FoodsUrl}?pagecount=3";

        // Act
        var response = await _client.GetAsync(url, Ct);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(response.Headers.Contains("X-Pagination"));
        var json = await ReadJsonAsync(response);
        Assert.Equal(3, json["items"]!.AsArray().Count);
        Assert.Equal(4, json["pagination"]!["totalCount"]!.GetValue<int>());
        Assert.Equal(2, json["pagination"]!["totalPages"]!.GetValue<int>());
        Assert.Contains(json["links"]!.AsArray(), l => l!["rel"]!.GetValue<string>() == "next");
    }

    [Fact]
    public async Task GetAllFoods_ItemsUseCreatedAtAndV2Links()
    {
        // Arrange
        var url = FoodsUrl;

        // Act
        var response = await _client.GetAsync(url, Ct);

        // Assert
        var item = (await ReadJsonAsync(response))["items"]![0]!;
        Assert.NotNull(item["createdAt"]);
        Assert.Null(item["created"]);
        Assert.All(item["links"]!.AsArray(), l => Assert.Contains("/api/v2/foods", l!["href"]!.GetValue<string>()));
    }

    [Fact]
    public async Task GetAllFoods_OrderByCreatedAt_IsAccepted()
    {
        // Arrange
        var url = $"{FoodsUrl}?orderby=createdAt%20desc";

        // Act
        var response = await _client.GetAsync(url, Ct);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var selfLink = (await ReadJsonAsync(response))["links"]![0]!["href"]!.GetValue<string>();
        Assert.Contains("orderby=createdAt", selfLink);
    }

    [Fact]
    public async Task GetAllFoods_OrderByV1FieldName_ReturnsBadRequest()
    {
        // Arrange
        var url = $"{FoodsUrl}?orderby=created";

        // Act
        var response = await _client.GetAsync(url, Ct);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task AddFood_SetsCreatedAtOnServerAndReturnsV2Location()
    {
        // Arrange
        var food = new { name = "Soup", type = "Starter", calories = 200, createdAt = "2001-01-01T00:00:00Z" };
        var before = DateTime.UtcNow.AddSeconds(-5);

        // Act
        var response = await _client.PostAsJsonAsync(FoodsUrl, food, Ct);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.EndsWith("/api/v2/foods/5", response.Headers.Location!.ToString());
        var createdAt = (await ReadJsonAsync(response))["createdAt"]!.GetValue<DateTime>();
        Assert.True(createdAt >= before, $"createdAt {createdAt:O} should be set by the server");
    }

    [Fact]
    public async Task UpdateFood_KeepsCreatedAt()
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
        Assert.Equal(original["createdAt"]!.GetValue<DateTime>(), json["createdAt"]!.GetValue<DateTime>());
    }

    [Fact]
    public async Task PartiallyUpdateFood_ValidPatch_UpdatesField()
    {
        // Arrange
        var patch = new StringContent("[{\"op\":\"replace\",\"path\":\"/calories\",\"value\":5}]", Encoding.UTF8, "application/json-patch+json");

        // Act
        var response = await _client.PatchAsync($"{FoodsUrl}/1", patch, Ct);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(5, (await ReadJsonAsync(response))["calories"]!.GetValue<int>());
    }

    [Fact]
    public async Task PartiallyUpdateFood_CreatedAtIsNotPatchable()
    {
        // Arrange
        var patch = new StringContent("[{\"op\":\"replace\",\"path\":\"/createdAt\",\"value\":\"2001-01-01T00:00:00Z\"}]", Encoding.UTF8, "application/json-patch+json");

        // Act
        var response = await _client.PatchAsync($"{FoodsUrl}/1", patch, Ct);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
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
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync(url, Ct)).StatusCode);
    }

    [Fact]
    public async Task GetRandomMeal_ReturnsOneFoodPerCourseAsItems()
    {
        // Arrange
        var url = $"{FoodsUrl}/getrandommeal";

        // Act
        var response = await _client.GetAsync(url, Ct);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await ReadJsonAsync(response);
        var types = json["items"]!.AsArray().Select(f => f!["type"]!.GetValue<string>());
        Assert.Equal(["Starter", "Main", "Dessert"], types);
        Assert.EndsWith("/api/v2/foods/getrandommeal", json["links"]![0]!["href"]!.GetValue<string>());
    }

    [Fact]
    public async Task V1_IsUnchanged_StillUsesCreatedAndPaginationHeader()
    {
        // Arrange
        var url = "/api/v1/foods";

        // Act
        var response = await _client.GetAsync(url, Ct);

        // Assert
        Assert.True(response.Headers.Contains("X-Pagination"));
        var item = (await ReadJsonAsync(response))["value"]![0]!;
        Assert.NotNull(item["created"]);
        Assert.Null(item["createdAt"]);
    }
}
