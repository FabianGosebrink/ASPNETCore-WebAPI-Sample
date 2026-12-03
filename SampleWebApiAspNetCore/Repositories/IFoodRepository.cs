using SampleWebApiAspNetCore.Entities;
using SampleWebApiAspNetCore.Models;

namespace SampleWebApiAspNetCore.Repositories
{
    public interface IFoodRepository
    {
        Task<FoodEntity?> GetSingleAsync(int id, CancellationToken cancellationToken = default);
        void Add(FoodEntity item);
        void Delete(FoodEntity item);
        FoodEntity Update(FoodEntity item);
        Task<List<FoodEntity>> GetAllAsync(QueryParameters queryParameters, CancellationToken cancellationToken = default);
        Task<List<FoodEntity>> GetRandomMealAsync(CancellationToken cancellationToken = default);
        Task<int> CountAsync(QueryParameters queryParameters, CancellationToken cancellationToken = default);
        Task<bool> SaveAsync(CancellationToken cancellationToken = default);
    }
}
