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

## API versions

Both versions serve the same foods. v2 shows the kind of breaking change API versioning exists for:

| | v1 (`/api/v1/foods`) | v2 (`/api/v2/foods`) |
|---|---|---|
| Collection body | `{ value, links }` | `{ items, pagination, links }` |
| Paging metadata | `X-Pagination` response header | `pagination` object in the body |
| Creation time | `created`, can be set by the client | `createdAt`, always set by the server |
| Sort by creation time | `orderby=created` | `orderby=createdAt` |

## Trying the API

Start the API with `dotnet run --project SampleWebApiAspNetCore`. It listens on `http://localhost:5124` and `https://localhost:7124`.

- **Scalar:** the API reference at `http://localhost:5124/scalar` lets you send every request from the browser. The OpenAPI documents are served at `/openapi/v1.json` and `/openapi/v2.json`. Both are only available in Development.
- **`.http` file:** [`SampleWebApiAspNetCore.http`](SampleWebApiAspNetCore/SampleWebApiAspNetCore.http) has a request for every endpoint. Run it from Visual Studio, Rider, or VS Code with the REST Client extension.

![Scalar API reference](./.github/scalar.jpg)

The examples below are real responses from a freshly seeded database, using v1. Every food carries `links` to the actions you can take on it (HATEOAS).

### Get all foods

`page`, `pageCount` (at most 50), `query` (matches the name or calories) and `orderby` (`id`, `name`, `type`, `calories` or `created`, optionally followed by `asc` or `desc`) are all optional.

```http
GET /api/v1/foods?pageCount=2
```

```http
HTTP/1.1 200 OK
X-Pagination: {"totalCount":4,"pageSize":2,"currentPage":1,"totalPages":2}
```

```json
{
  "value": [
    {
      "id": 2,
      "name": "Hamburger",
      "type": "Main",
      "calories": 1100,
      "created": "2026-12-03T18:11:42.486437Z",
      "links": [
        { "href": "http://localhost:5124/api/v1/foods/2", "rel": "self", "method": "GET" },
        { "href": "http://localhost:5124/api/v1/foods/2", "rel": "delete", "method": "DELETE" },
        { "href": "http://localhost:5124/api/v1/foods", "rel": "create_food", "method": "POST" },
        { "href": "http://localhost:5124/api/v1/foods/2", "rel": "update_food", "method": "PUT" },
        { "href": "http://localhost:5124/api/v1/foods/2", "rel": "patch_food", "method": "PATCH" }
      ]
    },
    { "id": 1, "name": "Lasagne", "type": "Starter", "...": "..." }
  ],
  "links": [
    { "href": "http://localhost:5124/api/v1/foods?pagecount=2&page=1&orderby=Name", "rel": "self", "method": "GET" },
    { "href": "http://localhost:5124/api/v1/foods?pagecount=2&page=1&orderby=Name", "rel": "first", "method": "GET" },
    { "href": "http://localhost:5124/api/v1/foods?pagecount=2&page=2&orderby=Name", "rel": "last", "method": "GET" },
    { "href": "http://localhost:5124/api/v1/foods?pagecount=2&page=2&orderby=Name", "rel": "next", "method": "GET" },
    { "href": "http://localhost:5124/api/v1/foods", "rel": "create", "method": "POST" }
  ]
}
```

### Get a single food

```http
GET /api/v1/foods/2
```

Returns `200 OK` with the food and its `links`, in the same shape as an item in the list above, or `404 Not Found` if the id doesn't exist.

### Get a random meal

```http
GET /api/v1/foods/GetRandomMeal
```

Returns one random starter, main and dessert.

### Create a food

`type` is `Starter`, `Main` or `Dessert`. `created` is optional and defaults to now.

```http
POST /api/v1/foods
Content-Type: application/json

{
  "name": "Lasagne",
  "type": "Main",
  "calories": 3000
}
```

```http
HTTP/1.1 201 Created
Location: http://localhost:5124/api/v1/foods/5
```

```json
{
  "id": 5,
  "name": "Lasagne",
  "type": "Main",
  "calories": 3000,
  "created": "2026-12-03T18:11:42.904256Z",
  "links": [
    { "href": "http://localhost:5124/api/v1/foods/5", "rel": "self", "method": "GET" },
    { "href": "http://localhost:5124/api/v1/foods/5", "rel": "delete", "method": "DELETE" },
    { "href": "http://localhost:5124/api/v1/foods", "rel": "create_food", "method": "POST" },
    { "href": "http://localhost:5124/api/v1/foods/5", "rel": "update_food", "method": "PUT" },
    { "href": "http://localhost:5124/api/v1/foods/5", "rel": "patch_food", "method": "PATCH" }
  ]
}
```

All timestamps are returned in UTC.

### Replace a food

```http
PUT /api/v1/foods/5
Content-Type: application/json

{
  "name": "Lasagne2",
  "type": "Main",
  "calories": 3000
}
```

Returns `200 OK` with the updated food.

### Partially update a food

PATCH takes a [JSON Patch](https://datatracker.ietf.org/doc/html/rfc6902) document and must be sent as `application/json-patch+json`. Plain `application/json` is rejected with `415 Unsupported Media Type`.

```http
PATCH /api/v1/foods/5
Content-Type: application/json-patch+json

[
  { "op": "replace", "path": "/name", "value": "mynewname" }
]
```

Returns `200 OK` with the updated food.

### Delete a food

```http
DELETE /api/v1/foods/5
```

Returns `204 No Content`.

### Errors

Errors are returned as [problem details](https://datatracker.ietf.org/doc/html/rfc9457) (`application/problem+json`). For example, a POST without a name or type:

```http
HTTP/1.1 400 Bad Request
Content-Type: application/problem+json
```

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "name": ["The Name field is required."],
    "type": ["The Type field is required."]
  },
  "traceId": "00-52d1aa2d443f3e082d356e9195f25f0d-2ab1c7a50dd8bcf5-02"
}
```

### v2

v2 has the same endpoints under `/api/v2/foods`. The collection response carries the paging metadata in the body instead of a header:

```http
GET /api/v2/foods?pageCount=2
```

```json
{
  "items": [
    {
      "id": 2,
      "name": "Hamburger",
      "type": "Main",
      "calories": 1100,
      "createdAt": "2026-12-03T18:11:42.486437Z",
      "links": [
        { "href": "http://localhost:5124/api/v2/foods/2", "rel": "self", "method": "GET" },
        { "href": "http://localhost:5124/api/v2/foods/2", "rel": "delete", "method": "DELETE" },
        { "href": "http://localhost:5124/api/v2/foods", "rel": "create_food", "method": "POST" },
        { "href": "http://localhost:5124/api/v2/foods/2", "rel": "update_food", "method": "PUT" },
        { "href": "http://localhost:5124/api/v2/foods/2", "rel": "patch_food", "method": "PATCH" }
      ]
    },
    { "id": 1, "name": "Lasagne", "type": "Starter", "...": "..." }
  ],
  "pagination": { "totalCount": 4, "pageSize": 2, "currentPage": 1, "totalPages": 2 },
  "links": ["... same as v1, with /api/v2/ ..."]
}
```
