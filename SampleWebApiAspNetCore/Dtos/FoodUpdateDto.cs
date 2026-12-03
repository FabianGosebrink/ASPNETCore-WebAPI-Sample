using System.ComponentModel.DataAnnotations;
using SampleWebApiAspNetCore.Entities;

namespace SampleWebApiAspNetCore.Dtos;

// Mutable (set, not init) because JSON Patch applies operations to an existing instance.
public record FoodUpdateDto
{
    [Required]
    [StringLength(100)]
    public string? Name { get; set; }

    [Range(0, int.MaxValue)]
    public int Calories { get; set; }

    // Nullable so that a missing value fails [Required] instead of silently becoming Starter
    [Required]
    public FoodType? Type { get; set; }

    public DateTime Created { get; set; }
}
