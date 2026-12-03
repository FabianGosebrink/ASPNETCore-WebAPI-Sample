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
                    options.JsonSerializerOptions.Converters.Add(new UtcDateTimeJsonConverter());
                });

// One OpenAPI document per API version, rendered with Scalar in Development
builder.Services.AddVersionedOpenApi();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddCustomCors("AllowAllOrigins");

builder.Services.AddSingleton<ISeedDataService, SeedDataService>();
builder.Services.AddScoped<IFoodRepository, FoodRepository>();
builder.Services.AddScoped<ILinkService, LinkService>();

builder.Services.AddHttpContextAccessor();

builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddVersioning();

builder.Services.AddDbContext<FoodDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("FoodDatabase")));

TypeAdapterConfig.GlobalSettings.Scan(typeof(Program).Assembly);
builder.Services.AddMapster();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();
app.UseStatusCodePages();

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

await app.InitializeDatabaseAsync();

app.UseCors("AllowAllOrigins");
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
