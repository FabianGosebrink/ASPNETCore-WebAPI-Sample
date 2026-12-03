using System.ComponentModel.DataAnnotations;

namespace SampleWebApiAspNetCore.Models;

public class QueryParameters
{
    private const int MaxPageCount = 50;

    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, MaxPageCount)]
    public int PageCount
    {
        get;
        set => field = Math.Min(value, MaxPageCount);
    } = MaxPageCount;

    public string? Query { get; set; } = "";

    public string OrderBy { get; set; } = "Name";
}
