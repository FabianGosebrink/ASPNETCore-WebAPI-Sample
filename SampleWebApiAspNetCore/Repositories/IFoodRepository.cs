using SampleWebApiAspNetCore.Entities;
using SampleWebApiAspNetCore.Models;

namespace SampleWebApiAspNetCore.Repositories
{
    public interface IFoodRepository
    {
        FoodEntity? GetSingle(int id);
        void Add(FoodEntity item);
        void Delete(FoodEntity item);
        FoodEntity Update(FoodEntity item);
        IQueryable<FoodEntity> GetAll(QueryParameters queryParameters);
        ICollection<FoodEntity> GetRandomMeal();
        int Count(QueryParameters queryParameters);
        bool Save();
    }
}
