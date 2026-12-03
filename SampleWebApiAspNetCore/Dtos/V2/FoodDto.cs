using SampleWebApiAspNetCore.Entities;

namespace SampleWebApiAspNetCore.Dtos.V2;

public record FoodDto
{
    public int Id { get; init; }
    public string? Name { get; init; }
    public FoodType Type { get; init; }
    public int Calories { get; init; }

    /// <summary>When the food was created (UTC). Set by the server.</summary>
    public DateTime CreatedAt { get; init; }
}
