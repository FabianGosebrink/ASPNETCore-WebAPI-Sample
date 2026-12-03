using SampleWebApiAspNetCore.Entities;
using System.ComponentModel.DataAnnotations;

namespace SampleWebApiAspNetCore.Dtos
{
    public class FoodCreateDto
    {
        [Required]
        [StringLength(100)]
        public string? Name { get; set; }

        // Nullable so that a missing value fails [Required] instead of silently becoming Starter
        [Required]
        public FoodType? Type { get; set; }

        [Range(0, int.MaxValue)]
        public int Calories { get; set; }

        public DateTime Created { get; set; }
    }
}
