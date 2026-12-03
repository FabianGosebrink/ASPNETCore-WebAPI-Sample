using Asp.Versioning.ApiExplorer;
using Microsoft.OpenApi;

namespace SampleWebApiAspNetCore.Helpers
{
    public static class OpenApiExtension
    {
        /// <summary>
        /// Registers one OpenAPI document per API version, served at /openapi/{documentName}.json.
        /// </summary>
        public static void AddVersionedOpenApi(this IServiceCollection services)
        {
            foreach (var version in ApiVersions.All)
            {
                services.AddOpenApi(ApiVersions.DocumentName(version), options =>
                {
                    options.AddDocumentTransformer((document, context, _) =>
                    {
                        var description = context.ApplicationServices
                            .GetRequiredService<IApiVersionDescriptionProvider>()
                            .ApiVersionDescriptions
                            .Single(d => d.GroupName == context.DocumentName);

                        document.Info = CreateInfoForApiVersion(description);

                        return Task.CompletedTask;
                    });
                });
            }
        }

        private static OpenApiInfo CreateInfoForApiVersion(ApiVersionDescription description)
        {
            var info = new OpenApiInfo
            {
                Title = "Sample API",
                Version = description.ApiVersion.ToString(),
                Description = "A sample application with OpenAPI, Scalar, and API versioning.",
            };

            if (description.IsDeprecated)
            {
                info.Description += " This API version has been deprecated.";
            }

            return info;
        }
    }
}
