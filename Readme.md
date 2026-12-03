# ASP.NET Core WebApi Sample with HATEOAS, Versioning, OpenAPI & Scalar

In this repository I want to give a plain starting point at how to build a WebAPI with ASP.NET Core.

This repository contains a controller which is dealing with FoodItems. You can GET/POST/PUT/PATCH and DELETE them.

Hope this helps.

## Requirements

- [.NET 11 SDK](https://dotnet.microsoft.com/download) (pinned in `global.json`)

```
dotnet run --project SampleWebApiAspNetCore
```

## Database

The API stores its data in SQLite (`food.db` next to the app, configured by `ConnectionStrings:FoodDatabase`). EF Core migrations are applied and sample data is seeded on startup.

To change the model, add a migration with the local `dotnet-ef` tool:

```
dotnet tool restore
dotnet ef migrations add <Name> --project SampleWebApiAspNetCore --output-dir Repositories/Migrations
```

## Tests

```
dotnet test
```

The integration tests in `SampleWebApiAspNetCore.Tests` host the API in memory with `WebApplicationFactory` against an in-memory SQLite database (xUnit v3 on Microsoft.Testing.Platform).

## Docker

```
docker compose up --build
```

The database is kept in the `food-data` volume. The API is then available at `http://localhost:5000/api/v1/foods` and the Scalar API reference at `http://localhost:5000/scalar`.

See the examples here: 

## API versions

Both versions serve the same foods. v2 shows the kind of breaking change API versioning exists for:

| | v1 (`/api/v1/foods`) | v2 (`/api/v2/foods`) |
|---|---|---|
| Collection body | `{ value, links }` | `{ items, pagination, links }` |
| Paging metadata | `X-Pagination` response header | `pagination` object in the body |
| Creation time | `created`, can be set by the client | `createdAt`, always set by the server |
| Sort by creation time | `orderby=created` | `orderby=createdAt` |

The version can also be sent as an `x-api-version` header or media type parameter.

## Versions

``` http://localhost:5124/scalar ```

The OpenAPI documents are served at `/openapi/v1.json` and `/openapi/v2.json` (Development only).

![Scalar API reference](./.github/scalar.jpg)

## GET all Foods

``` http://localhost:5124/api/v1/foods ```

![ASPNETCOREWebAPIGET](./.github/get.jpg)

## GET single food

``` http://localhost:5124/api/v1/foods/2 ```

![ASPNETCOREWebAPIGET](./.github/getSingle.jpg)

## POST a foodItem

``` http://localhost:5124/api/v1/foods ```

```javascript
  {
      "name": "Lasagne",
      "type": "Main",
      "calories": 3000,
      "created": "2017-09-16T17:50:08.1510899+02:00"
  }
```

![ASPNETCOREWebAPIGET](./.github/post.jpg)

## PUT a foodItem

``` http://localhost:5124/api/v1/foods/5 ```

``` javascript
{
    "name": "Lasagne2",
    "type": "Main",
    "calories": 3000,
    "created": "2017-09-16T17:50:08.1510899+02:00"
}
```

![ASPNETCOREWebAPIGET](./.github/put.jpg)


## PATCH a foodItem

``` http://localhost:5124/api/v1/foods/5 ```

``` javascript
[
  { "op": "replace", "path": "/name", "value": "mynewname" }
]
```

![ASPNETCOREWebAPIGET](./.github/patch.jpg)

## DELETE a foodItem

``` http://localhost:5124/api/v1/foods/5 ```


![ASPNETCOREWebAPIGET](./.github/delete.jpg)
