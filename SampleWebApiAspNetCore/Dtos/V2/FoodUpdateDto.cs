using System.ComponentModel.DataAnnotations;
using SampleWebApiAspNetCore.Entities;

namespace SampleWebApiAspNetCore.Dtos.V2;

// Mutable (set, not init) because JSON Patch applies operations to an existing instance.
public record FoodUpdateDto
{
    [Required]
    [StringLength(100)]
    public string? Name { get; set; }

    [Required]
    public FoodType? Type { get; set; }

    [Range(0, int.MaxValue)]
    public int Calories { get; set; }
}
