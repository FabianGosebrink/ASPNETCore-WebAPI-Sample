namespace SampleWebApiAspNetCore.Entities
{
    public class FoodEntity
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public FoodType Type { get; set; }
        public int Calories { get; set; }
        public DateTime Created { get; set; }
    }
}
