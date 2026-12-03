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
USER $APP_UID

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "SampleWebApiAspNetCore.dll"]
