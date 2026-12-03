using System.Text.Json.Serialization;

namespace SampleWebApiAspNetCore.Entities
{
    /// <summary>
    /// The course a food is served as. Serialized as its name ("Starter", "Main", "Dessert").
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter<FoodType>))]
    public enum FoodType
    {
        Starter,
        Main,
        Dessert
    }
}
