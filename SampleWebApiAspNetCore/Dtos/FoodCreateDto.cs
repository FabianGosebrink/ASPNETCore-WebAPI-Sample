using System.ComponentModel.DataAnnotations;

namespace SampleWebApiAspNetCore.Dtos
{
    public class FoodCreateDto
    {
        [Required]
        [StringLength(100)]
        public string? Name { get; set; }

        [StringLength(50)]
        public string? Type { get; set; }

        [Range(0, int.MaxValue)]
        public int Calories { get; set; }

        public DateTime Created { get; set; }
    }
}
