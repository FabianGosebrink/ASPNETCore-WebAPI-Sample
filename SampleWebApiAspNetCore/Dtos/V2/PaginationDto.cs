namespace SampleWebApiAspNetCore.Dtos.V2;

public record PaginationDto(int TotalCount, int PageSize, int CurrentPage, int TotalPages);
