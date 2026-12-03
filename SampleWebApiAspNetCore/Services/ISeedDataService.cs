using SampleWebApiAspNetCore.Repositories;

namespace SampleWebApiAspNetCore.Services
{
    public interface ISeedDataService
    {
        Task InitializeAsync(FoodDbContext context, CancellationToken cancellationToken = default);
    }
}
