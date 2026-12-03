using Asp.Versioning;
using MapsterMapper;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.AspNetCore.Mvc;
using SampleWebApiAspNetCore.Dtos;
using SampleWebApiAspNetCore.Entities;
using SampleWebApiAspNetCore.Helpers;
using SampleWebApiAspNetCore.Models;
using SampleWebApiAspNetCore.Repositories;
using SampleWebApiAspNetCore.Services;
using System.Text.Json;

namespace SampleWebApiAspNetCore.Controllers.v1
{
    [ApiController]
    [ApiVersion(ApiVersions.V1)]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class FoodsController : ControllerBase
    {
        private readonly IFoodRepository _foodRepository;
        private readonly IMapper _mapper;
        private readonly ILinkService _linkService;

        public FoodsController(
            IFoodRepository foodRepository,
            IMapper mapper,
            ILinkService linkService)
        {
            _foodRepository = foodRepository;
            _mapper = mapper;
            _linkService = linkService;
        }

        [HttpGet(Name = nameof(GetAllFoods))]
        public async Task<ActionResult> GetAllFoods(ApiVersion version, [FromQuery] QueryParameters queryParameters, CancellationToken cancellationToken)
        {
            if (!queryParameters.HasValidOrderBy())
            {
                ModelState.AddModelError(nameof(QueryParameters.OrderBy),
                    "OrderBy must be one of Id, Name, Type, Calories or Created, optionally followed by 'asc' or 'desc'.");
                return ValidationProblem(ModelState);
            }

            List<FoodEntity> foodItems = await _foodRepository.GetAllAsync(queryParameters, cancellationToken);

            var allItemCount = await _foodRepository.CountAsync(queryParameters, cancellationToken);

            var paginationMetadata = new
            {
                totalCount = allItemCount,
                pageSize = queryParameters.PageCount,
                currentPage = queryParameters.Page,
                totalPages = queryParameters.GetTotalPages(allItemCount)
            };

            Response.Headers["X-Pagination"] = JsonSerializer.Serialize(paginationMetadata);

            var links = _linkService.CreateLinksForCollection(queryParameters, allItemCount, version);
            var toReturn = foodItems
                .Select(x => _mapper.Map<FoodDto>(x))
                .Select(x => _linkService.ExpandSingleFoodItem(x, x.Id, version));

            return Ok(new
            {
                value = toReturn,
                links = links
            });
        }

        [HttpGet]
        [Route("{id:int}", Name = nameof(GetSingleFood))]
        public async Task<ActionResult> GetSingleFood(ApiVersion version, int id, CancellationToken cancellationToken)
        {
            FoodEntity? foodItem = await _foodRepository.GetSingleAsync(id, cancellationToken);

            if (foodItem == null)
            {
                return NotFound();
            }

            FoodDto item = _mapper.Map<FoodDto>(foodItem);

            return Ok(_linkService.ExpandSingleFoodItem(item, item.Id, version));
        }

        [HttpPost(Name = nameof(AddFood))]
        public async Task<ActionResult<FoodDto>> AddFood(ApiVersion version, [FromBody] FoodCreateDto foodCreateDto, CancellationToken cancellationToken)
        {
            FoodEntity toAdd = _mapper.Map<FoodEntity>(foodCreateDto);

            if (toAdd.Created == default)
            {
                toAdd.Created = DateTime.UtcNow;
            }

            _foodRepository.Add(toAdd);

            if (!await _foodRepository.SaveAsync(cancellationToken))
            {
                throw new Exception("Creating a fooditem failed on save.");
            }

            FoodDto foodDto = _mapper.Map<FoodDto>(toAdd);

            return CreatedAtRoute(nameof(GetSingleFood),
                new { version = version.ToString(), id = foodDto.Id },
                _linkService.ExpandSingleFoodItem(foodDto, foodDto.Id, version));
        }

        [HttpPatch("{id:int}", Name = nameof(PartiallyUpdateFood))]
        [Consumes("application/json-patch+json")]
        public async Task<ActionResult<FoodDto>> PartiallyUpdateFood(ApiVersion version, int id, [FromBody] JsonPatchDocument<FoodUpdateDto> patchDoc, CancellationToken cancellationToken)
        {
            FoodEntity? existingEntity = await _foodRepository.GetSingleAsync(id, cancellationToken);

            if (existingEntity == null)
            {
                return NotFound();
            }

            FoodUpdateDto foodUpdateDto = _mapper.Map<FoodUpdateDto>(existingEntity);
            patchDoc.ApplyTo(foodUpdateDto, error => ModelState.AddModelError(error.Operation?.path ?? string.Empty, error.ErrorMessage));

            if (!ModelState.IsValid || !TryValidateModel(foodUpdateDto))
            {
                return ValidationProblem(ModelState);
            }

            _mapper.Map(foodUpdateDto, existingEntity);
            FoodEntity updated = _foodRepository.Update(existingEntity);

            if (!await _foodRepository.SaveAsync(cancellationToken))
            {
                throw new Exception("Updating a fooditem failed on save.");
            }

            FoodDto foodDto = _mapper.Map<FoodDto>(updated);

            return Ok(_linkService.ExpandSingleFoodItem(foodDto, foodDto.Id, version));
        }

        [HttpDelete]
        [Route("{id:int}", Name = nameof(RemoveFood))]
        public async Task<ActionResult> RemoveFood(int id, CancellationToken cancellationToken)
        {
            FoodEntity? foodItem = await _foodRepository.GetSingleAsync(id, cancellationToken);

            if (foodItem == null)
            {
                return NotFound();
            }

            _foodRepository.Delete(foodItem);

            if (!await _foodRepository.SaveAsync(cancellationToken))
            {
                throw new Exception("Deleting a fooditem failed on save.");
            }

            return NoContent();
        }

        [HttpPut]
        [Route("{id:int}", Name = nameof(UpdateFood))]
        public async Task<ActionResult<FoodDto>> UpdateFood(ApiVersion version, int id, [FromBody] FoodUpdateDto foodUpdateDto, CancellationToken cancellationToken)
        {
            FoodEntity? existingFoodItem = await _foodRepository.GetSingleAsync(id, cancellationToken);

            if (existingFoodItem == null)
            {
                return NotFound();
            }

            DateTime originalCreated = existingFoodItem.Created;
            _mapper.Map(foodUpdateDto, existingFoodItem);

            if (foodUpdateDto.Created == default)
            {
                existingFoodItem.Created = originalCreated;
            }

            _foodRepository.Update(existingFoodItem);

            if (!await _foodRepository.SaveAsync(cancellationToken))
            {
                throw new Exception("Updating a fooditem failed on save.");
            }

            FoodDto foodDto = _mapper.Map<FoodDto>(existingFoodItem);

            return Ok(_linkService.ExpandSingleFoodItem(foodDto, foodDto.Id, version));
        }

        [HttpGet("GetRandomMeal", Name = nameof(GetRandomMeal))]
        public async Task<ActionResult> GetRandomMeal(ApiVersion version, CancellationToken cancellationToken)
        {
            List<FoodEntity> foodItems = await _foodRepository.GetRandomMealAsync(cancellationToken);

            IEnumerable<FoodDto> dtos = foodItems.Select(x => _mapper.Map<FoodDto>(x));

            var links = new List<LinkDto>
            {
                new(Url.Link(nameof(GetRandomMeal), new { version = version.ToString() })!, "self", "GET")
            };

            return Ok(new
            {
                value = dtos,
                links = links
            });
        }
    }
}
