using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace SampleWebApiAspNetCore.Repositories;

/// <summary>
/// Stores every DateTime as UTC and reads it back with DateTimeKind.Utc, so the API always returns
/// UTC timestamps ("...Z"). Local times are converted; times without a kind are treated as UTC.
/// </summary>
/// <remarks>
/// DateTime is used instead of DateTimeOffset because the SQLite provider cannot order by DateTimeOffset,
/// and "Created" is one of the sortable fields.
/// </remarks>
public class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    v => v.Kind == DateTimeKind.Local ? v.ToUniversalTime() : DateTime.SpecifyKind(v, DateTimeKind.Utc),
    v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
