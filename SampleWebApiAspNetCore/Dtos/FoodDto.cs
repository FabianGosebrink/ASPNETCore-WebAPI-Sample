using SampleWebApiAspNetCore.Entities;

namespace SampleWebApiAspNetCore.Dtos;

public record FoodDto
{
    public int Id { get; init; }
    public string? Name { get; init; }
    public FoodType Type { get; init; }
    public int Calories { get; init; }
    public DateTime Created { get; init; }
}
