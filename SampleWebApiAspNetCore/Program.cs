using System.Text.Json;
using Mapster;
using Microsoft.EntityFrameworkCore;
using SampleWebApiAspNetCore.Helpers;
using SampleWebApiAspNetCore.Repositories;
using SampleWebApiAspNetCore.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    // Resources are expanded into dictionaries to add HATEOAS links,
                    // so camel-case the dictionary keys as well as the property names.
                    options.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
                });

// One OpenAPI document per API version, rendered with Scalar in Development
builder.Services.AddVersionedOpenApi();

builder.Services.AddCustomCors("AllowAllOrigins");

builder.Services.AddSingleton<ISeedDataService, SeedDataService>();
builder.Services.AddScoped<IFoodRepository, FoodSqlRepository>();
builder.Services.AddScoped<ILinkService, LinkService>();

builder.Services.AddHttpContextAccessor();

builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddVersioning();

builder.Services.AddDbContext<FoodDbContext>(opt =>
    opt.UseInMemoryDatabase("FoodDatabase"));

builder.Services.AddMapster();

var app = builder.Build();

var loggerFactory = app.Services.GetRequiredService<ILoggerFactory>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("Sample API");

        foreach (var description in app.DescribeApiVersions())
        {
            options.AddDocument(description.GroupName, description.GroupName.ToUpperInvariant());
        }
    });
}
else
{
    app.AddProductionExceptionHandling(loggerFactory);
}

// The in-memory database starts empty on every run, so seed it in all environments.
app.SeedData();

app.UseCors("AllowAllOrigins");
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
