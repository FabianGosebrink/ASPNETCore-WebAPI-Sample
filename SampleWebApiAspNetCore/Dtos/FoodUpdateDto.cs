using System.ComponentModel.DataAnnotations;

namespace SampleWebApiAspNetCore.Dtos
{
    public class FoodUpdateDto
    {
        [Required]
        [StringLength(100)]
        public string? Name { get; set; }

        [Range(0, int.MaxValue)]
        public int Calories { get; set; }

        [StringLength(50)]
        public string? Type { get; set; }

        public DateTime Created { get; set; }
    }
}
