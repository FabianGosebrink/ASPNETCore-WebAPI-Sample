using SampleWebApiAspNetCore.Entities;
using SampleWebApiAspNetCore.Helpers;
using SampleWebApiAspNetCore.Models;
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

        public FoodEntity? GetSingle(int id)
        {
            return _foodDbContext.FoodItems.FirstOrDefault(x => x.Id == id);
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

        public IQueryable<FoodEntity> GetAll(QueryParameters queryParameters)
        {
            return Filter(queryParameters)
                .OrderBy(queryParameters.OrderBy)
                .Skip(queryParameters.PageCount * (queryParameters.Page - 1))
                .Take(queryParameters.PageCount);
        }

        public int Count(QueryParameters queryParameters)
        {
            return Filter(queryParameters).Count();
        }

        public bool Save()
        {
            return _foodDbContext.SaveChanges() >= 0;
        }

        public ICollection<FoodEntity> GetRandomMeal()
        {
            // A course is skipped when there is no food of that type yet.
            return new[] { "Starter", "Main", "Dessert" }
                .Select(GetRandomItem)
                .OfType<FoodEntity>()
                .ToList();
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

        private FoodEntity? GetRandomItem(string type)
        {
            return _foodDbContext.FoodItems
                .Where(x => x.Type == type)
                .OrderBy(o => Guid.NewGuid())
                .FirstOrDefault();
        }
    }
}
