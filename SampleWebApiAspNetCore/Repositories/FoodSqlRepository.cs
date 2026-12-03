using SampleWebApiAspNetCore.Entities;
using SampleWebApiAspNetCore.Helpers;
using SampleWebApiAspNetCore.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace SampleWebApiAspNetCore.Repositories
{
    public class FoodSqlRepository : IFoodRepository
    {
        private readonly FoodDbContext _foodDbContext;

        public FoodSqlRepository(FoodDbContext foodDbContext)
        {
            _foodDbContext = foodDbContext;
        }

        public Task<FoodEntity?> GetSingleAsync(int id, CancellationToken cancellationToken = default)
        {
            return _foodDbContext.FoodItems.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public void Add(FoodEntity item)
        {
            _foodDbContext.FoodItems.Add(item);
        }

        public void Delete(FoodEntity item)
        {
            _foodDbContext.FoodItems.Remove(item);
        }

        public FoodEntity Update(FoodEntity item)
        {
            _foodDbContext.FoodItems.Update(item);
            return item;
        }

        public Task<List<FoodEntity>> GetAllAsync(QueryParameters queryParameters, CancellationToken cancellationToken = default)
        {
            return Filter(queryParameters)
                .OrderBy(queryParameters.OrderBy)
                .Skip(queryParameters.PageCount * (queryParameters.Page - 1))
                .Take(queryParameters.PageCount)
                .ToListAsync(cancellationToken);
        }

        public Task<int> CountAsync(QueryParameters queryParameters, CancellationToken cancellationToken = default)
        {
            return Filter(queryParameters).CountAsync(cancellationToken);
        }

        public async Task<bool> SaveAsync(CancellationToken cancellationToken = default)
        {
            return await _foodDbContext.SaveChangesAsync(cancellationToken) >= 0;
        }

        public async Task<List<FoodEntity>> GetRandomMealAsync(CancellationToken cancellationToken = default)
        {
            var meal = new List<FoodEntity>();

            foreach (var type in new[] { "Starter", "Main", "Dessert" })
            {
                // A course is skipped when there is no food of that type yet.
                var item = await GetRandomItemAsync(type, cancellationToken);

                if (item is not null)
                {
                    meal.Add(item);
                }
            }

            return meal;
        }

        private IQueryable<FoodEntity> Filter(QueryParameters queryParameters)
        {
            IQueryable<FoodEntity> items = _foodDbContext.FoodItems;

            if (queryParameters.HasQuery())
            {
                // ToLower() and int.ToString() can be translated to SQL by relational providers,
                // unlike ToLowerInvariant().
                var query = queryParameters.Query!.Trim().ToLower();

                items = items.Where(x => x.Calories.ToString().Contains(query)
                    || (x.Name != null && x.Name.ToLower().Contains(query)));
            }

            return items;
        }

        private Task<FoodEntity?> GetRandomItemAsync(string type, CancellationToken cancellationToken)
        {
            return _foodDbContext.FoodItems
                .Where(x => x.Type == type)
                .OrderBy(o => EF.Functions.Random())
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
