using Asp.Versioning;
using MapsterMapper;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.AspNetCore.Mvc;
using SampleWebApiAspNetCore.Dtos.V2;
using SampleWebApiAspNetCore.Entities;
using SampleWebApiAspNetCore.Helpers;
using SampleWebApiAspNetCore.Models;
using SampleWebApiAspNetCore.Repositories;
using SampleWebApiAspNetCore.Services;

namespace SampleWebApiAspNetCore.Controllers.v2;

/// <summary>
/// Version 2 of the foods API. Compared to v1:
/// <list type="bullet">
/// <item>collections return <c>items</c> and a <c>pagination</c> object in the body instead of the <c>X-Pagination</c> header,</item>
/// <item><c>created</c> is renamed to <c>createdAt</c> and is always set by the server.</item>
/// </list>
/// </summary>
[ApiController]
[ApiVersion(ApiVersions.V2)]
[Route("api/v{version:apiVersion}/[controller]")]
public class FoodsController(
    IFoodRepository foodRepository,
    IMapper mapper,
    ILinkService linkService) : ControllerBase
{
    private static readonly string[] SortableFields = ["Id", "Name", "Type", "Calories", "CreatedAt"];

    [HttpGet]
    public async Task<ActionResult> GetAllFoods(ApiVersion version, [FromQuery] QueryParameters queryParameters, CancellationToken cancellationToken)
    {
        if (!queryParameters.HasValidOrderBy(SortableFields))
        {
            ModelState.AddModelError(nameof(QueryParameters.OrderBy),
                "OrderBy must be one of Id, Name, Type, Calories or CreatedAt, optionally followed by 'asc' or 'desc'.");
            return ValidationProblem(ModelState);
        }

        QueryParameters entityQuery = ToEntityQuery(queryParameters);

        List<FoodEntity> foodItems = await foodRepository.GetAllAsync(entityQuery, cancellationToken);
        int totalCount = await foodRepository.CountAsync(entityQuery, cancellationToken);

        var items = foodItems
            .Select(mapper.Map<FoodDto>)
            .Select(food => linkService.ExpandSingleFoodItem(food, food.Id, version));

        var pagination = new PaginationDto(
            totalCount,
            queryParameters.PageCount,
            queryParameters.Page,
            queryParameters.GetTotalPages(totalCount));

        return Ok(new
        {
            items,
            pagination,
            links = linkService.CreateLinksForCollection(queryParameters, totalCount, version)
        });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult> GetSingleFood(ApiVersion version, int id, CancellationToken cancellationToken)
    {
        FoodEntity? food = await foodRepository.GetSingleAsync(id, cancellationToken);

        if (food is null)
        {
            return NotFound();
        }

        return Ok(linkService.ExpandSingleFoodItem(mapper.Map<FoodDto>(food), id, version));
    }

    [HttpPost]
    public async Task<ActionResult<FoodDto>> AddFood(ApiVersion version, [FromBody] FoodCreateDto foodCreateDto, CancellationToken cancellationToken)
    {
        FoodEntity toAdd = mapper.Map<FoodEntity>(foodCreateDto);
        toAdd.Created = DateTime.UtcNow;

        foodRepository.Add(toAdd);
        await foodRepository.SaveAsync(cancellationToken);

        FoodDto foodDto = mapper.Map<FoodDto>(toAdd);

        return CreatedAtAction(nameof(GetSingleFood),
            new { version = version.ToString(), id = foodDto.Id },
            linkService.ExpandSingleFoodItem(foodDto, foodDto.Id, version));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<FoodDto>> UpdateFood(ApiVersion version, int id, [FromBody] FoodUpdateDto foodUpdateDto, CancellationToken cancellationToken)
    {
        FoodEntity? food = await foodRepository.GetSingleAsync(id, cancellationToken);

        if (food is null)
        {
            return NotFound();
        }

        // createdAt is not part of the update contract, so the stored value is kept.
        mapper.Map(foodUpdateDto, food);
        foodRepository.Update(food);
        await foodRepository.SaveAsync(cancellationToken);

        return Ok(linkService.ExpandSingleFoodItem(mapper.Map<FoodDto>(food), id, version));
    }

    [HttpPatch("{id:int}")]
    [Consumes("application/json-patch+json")]
    public async Task<ActionResult<FoodDto>> PartiallyUpdateFood(ApiVersion version, int id, [FromBody] JsonPatchDocument<FoodUpdateDto> patchDoc, CancellationToken cancellationToken)
    {
        FoodEntity? food = await foodRepository.GetSingleAsync(id, cancellationToken);

        if (food is null)
        {
            return NotFound();
        }

        FoodUpdateDto foodUpdateDto = mapper.Map<FoodUpdateDto>(food);
        patchDoc.ApplyTo(foodUpdateDto, error => ModelState.AddModelError(error.Operation?.path ?? string.Empty, error.ErrorMessage));

        if (!ModelState.IsValid || !TryValidateModel(foodUpdateDto))
        {
            return ValidationProblem(ModelState);
        }

        mapper.Map(foodUpdateDto, food);
        foodRepository.Update(food);
        await foodRepository.SaveAsync(cancellationToken);

        return Ok(linkService.ExpandSingleFoodItem(mapper.Map<FoodDto>(food), id, version));
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> RemoveFood(int id, CancellationToken cancellationToken)
    {
        FoodEntity? food = await foodRepository.GetSingleAsync(id, cancellationToken);

        if (food is null)
        {
            return NotFound();
        }

        foodRepository.Delete(food);
        await foodRepository.SaveAsync(cancellationToken);

        return NoContent();
    }

    [HttpGet("GetRandomMeal")]
    public async Task<ActionResult> GetRandomMeal(CancellationToken cancellationToken)
    {
        List<FoodEntity> foodItems = await foodRepository.GetRandomMealAsync(cancellationToken);

        return Ok(new
        {
            items = foodItems.Select(mapper.Map<FoodDto>),
            links = new List<LinkDto> { new(Url.ActionLink(nameof(GetRandomMeal))!, "self", "GET") }
        });
    }

    /// <summary>
    /// v2 exposes the creation time as "createdAt"; the entity property is still "Created".
    /// Returns a copy so that links keep the client's own parameter values.
    /// </summary>
    private static QueryParameters ToEntityQuery(QueryParameters queryParameters)
    {
        string[] orderBy = queryParameters.OrderBy.Split(' ', 2);
        bool isCreatedAt = orderBy[0].Equals("createdAt", StringComparison.OrdinalIgnoreCase);

        return new QueryParameters
        {
            Page = queryParameters.Page,
            PageCount = queryParameters.PageCount,
            Query = queryParameters.Query,
            OrderBy = isCreatedAt
                ? string.Join(' ', ["Created", .. orderBy.Skip(1)])
                : queryParameters.OrderBy
        };
    }
}
