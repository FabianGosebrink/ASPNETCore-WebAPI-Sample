using System.ComponentModel.DataAnnotations;
using SampleWebApiAspNetCore.Entities;

namespace SampleWebApiAspNetCore.Dtos.V2;

/// <summary>v2 no longer lets clients set the creation time; the server sets <c>createdAt</c>.</summary>
public record FoodCreateDto
{
    [Required]
    [StringLength(100)]
    public string? Name { get; init; }

    [Required]
    public FoodType? Type { get; init; }

    [Range(0, int.MaxValue)]
    public int Calories { get; init; }
}
