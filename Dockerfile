# Build stage
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY global.json SampleWebApiAspNetCore.sln ./
COPY SampleWebApiAspNetCore/SampleWebApiAspNetCore.csproj SampleWebApiAspNetCore/
RUN dotnet restore SampleWebApiAspNetCore/SampleWebApiAspNetCore.csproj

COPY SampleWebApiAspNetCore/ SampleWebApiAspNetCore/
RUN dotnet publish SampleWebApiAspNetCore/SampleWebApiAspNetCore.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
EXPOSE 8080

# SQLite database lives in a folder the non-root app user can write to (mount a volume here to keep data)
RUN mkdir -p /app/data && chown $APP_UID /app/data
ENV ConnectionStrings__FoodDatabase="Data Source=/app/data/food.db"
VOLUME /app/data

USER $APP_UID

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "SampleWebApiAspNetCore.dll"]
