using System.ComponentModel.DataAnnotations;
using SampleWebApiAspNetCore.Entities;

namespace SampleWebApiAspNetCore.Dtos;

public record FoodCreateDto
{
    [Required]
    [StringLength(100)]
    public string? Name { get; init; }

    // Nullable so that a missing value fails [Required] instead of silently becoming Starter
    [Required]
    public FoodType? Type { get; init; }

    [Range(0, int.MaxValue)]
    public int Calories { get; init; }

    public DateTime Created { get; init; }
}
