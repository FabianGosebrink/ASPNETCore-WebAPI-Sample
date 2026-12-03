using Asp.Versioning;

namespace SampleWebApiAspNetCore.Helpers
{
    /// <summary>
    /// The single list of API versions: used by the controllers' [ApiVersion] attributes
    /// and to register one OpenAPI document per version.
    /// </summary>
    public static class ApiVersions
    {
        public const string V1 = "1.0";
        public const string V2 = "2.0";

        public static readonly IReadOnlyList<string> All = [V1, V2];

        /// <summary>
        /// The OpenAPI document name for a version, matching the API explorer group name format 'v'VVV (e.g. "v1").
        /// </summary>
        public static string DocumentName(string version) => $"v{ApiVersionParser.Default.Parse(version).ToString("VVV")}";
    }
}
