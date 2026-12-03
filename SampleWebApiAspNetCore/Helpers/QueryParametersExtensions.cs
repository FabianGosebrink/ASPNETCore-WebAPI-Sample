using SampleWebApiAspNetCore.Models;

namespace SampleWebApiAspNetCore.Helpers;

public static class QueryParametersExtensions
{
    private static readonly string[] SortableFields = ["Id", "Name", "Type", "Calories", "Created"];

    public static bool HasPrevious(this QueryParameters queryParameters)
    {
        return queryParameters.Page > 1;
    }

    public static bool HasNext(this QueryParameters queryParameters, int totalCount)
    {
        return queryParameters.Page < queryParameters.GetTotalPages(totalCount);
    }

    public static int GetTotalPages(this QueryParameters queryParameters, int totalCount)
    {
        return (int)Math.Ceiling(totalCount / (double)queryParameters.PageCount);
    }

    public static bool HasQuery(this QueryParameters queryParameters)
    {
        return !string.IsNullOrWhiteSpace(queryParameters.Query);
    }

    /// <summary>
    /// Only allows "Field", "Field asc" or "Field desc" for known fields, so the value
    /// can be passed to Dynamic LINQ safely and an unknown field yields a 400 instead of a 500.
    /// </summary>
    public static bool HasValidOrderBy(this QueryParameters queryParameters) =>
        queryParameters.HasValidOrderBy(SortableFields);

    public static bool HasValidOrderBy(this QueryParameters queryParameters, IReadOnlyCollection<string> sortableFields)
    {
        var parts = queryParameters.OrderBy.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length is < 1 or > 2)
        {
            return false;
        }

        var fieldIsKnown = sortableFields.Contains(parts[0], StringComparer.OrdinalIgnoreCase);
        var directionIsValid = parts.Length == 1
            || parts[1].Equals("asc", StringComparison.OrdinalIgnoreCase)
            || parts[1].Equals("desc", StringComparison.OrdinalIgnoreCase);

        return fieldIsKnown && directionIsValid;
    }
}
