using Asp.Versioning;
using SampleWebApiAspNetCore.Helpers;
using SampleWebApiAspNetCore.Models;
using FoodsController = SampleWebApiAspNetCore.Controllers.v1.FoodsController;

namespace SampleWebApiAspNetCore.Services
{
    public class LinkService : ILinkService
    {
        private readonly LinkGenerator _linkGenerator;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LinkService(LinkGenerator linkGenerator, IHttpContextAccessor httpContextAccessor)
        {
            _linkGenerator = linkGenerator;
            _httpContextAccessor = httpContextAccessor;
        }

        public List<LinkDto> CreateLinksForCollection(QueryParameters queryParameters, int totalCount, ApiVersion version)
        {
            var links = new List<LinkDto>
            {
                new(CreatePageLink(queryParameters, queryParameters.Page, version), "self", "GET"),
                new(CreatePageLink(queryParameters, 1, version), "first", "GET"),
                new(CreatePageLink(queryParameters, Math.Max(1, queryParameters.GetTotalPages(totalCount)), version), "last", "GET")
            };

            if (queryParameters.HasNext(totalCount))
            {
                links.Add(new LinkDto(CreatePageLink(queryParameters, queryParameters.Page + 1, version), "next", "GET"));
            }

            if (queryParameters.HasPrevious())
            {
                links.Add(new LinkDto(CreatePageLink(queryParameters, queryParameters.Page - 1, version), "previous", "GET"));
            }

            links.Add(new LinkDto(CreateLink(nameof(FoodsController.AddFood), new { version = version.ToString() }), "create", "POST"));

            return links;
        }

        public IDictionary<string, object?> ExpandSingleFoodItem(object resource, int identifier, ApiVersion version)
        {
            var resourceToReturn = resource.ToDynamic();

            resourceToReturn.Add("links", GetLinksForSingleItem(identifier, version));

            return resourceToReturn;
        }

        private IEnumerable<LinkDto> GetLinksForSingleItem(int id, ApiVersion version)
        {
            var routeValues = new { version = version.ToString(), id };

            return new List<LinkDto>
            {
                new(CreateLink(nameof(FoodsController.GetSingleFood), routeValues), "self", "GET"),
                new(CreateLink(nameof(FoodsController.RemoveFood), routeValues), "delete", "DELETE"),
                new(CreateLink(nameof(FoodsController.AddFood), new { version = version.ToString() }), "create_food", "POST"),
                new(CreateLink(nameof(FoodsController.UpdateFood), routeValues), "update_food", "PUT"),
                new(CreateLink(nameof(FoodsController.PartiallyUpdateFood), routeValues), "patch_food", "PATCH")
            };
        }

        private string CreatePageLink(QueryParameters queryParameters, int page, ApiVersion version)
        {
            return CreateLink(nameof(FoodsController.GetAllFoods), new
            {
                version = version.ToString(),
                pagecount = queryParameters.PageCount,
                page,
                orderby = queryParameters.OrderBy,
                query = queryParameters.HasQuery() ? queryParameters.Query : null
            });
        }

        private string CreateLink(string routeName, object values)
        {
            var httpContext = _httpContextAccessor.HttpContext
                ?? throw new InvalidOperationException("Links can only be created during an HTTP request.");

            return _linkGenerator.GetUriByName(httpContext, routeName, values)
                ?? throw new InvalidOperationException($"No route named '{routeName}' could be found.");
        }
    }
}
