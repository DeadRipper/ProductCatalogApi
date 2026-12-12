# Product Catalog API

[![CI](https://github.com/DeadRipper/ProductCatalogApi/actions/workflows/ci.yml/badge.svg)](https://github.com/DeadRipper/ProductCatalogApi/actions/workflows/ci.yml)

A REST API for a product catalog on **ASP.NET Core 10**, **Entity Framework Core 10**, **SQL Server** and **Redis**. Reads use the cache-aside pattern with explicit invalidation on writes, and the service layer is covered by unit tests that run in CI.

## Tech Stack

| Technology | Purpose |
|---|---|
| ASP.NET Core 10 | Web API framework |
| Entity Framework Core 10 | ORM + migrations |
| SQL Server | Relational database |
| Redis | Distributed caching |
| xUnit + Moq + FluentAssertions | Unit testing |
| Swagger / OpenAPI | API documentation |

## Project Structure

```
src/
└── ProductCatalogApi/
    ├── Controllers/      # API endpoints
    ├── Data/             # AppDbContext + EF config
    ├── DTOs/             # Request / Response records
    ├── Migrations/       # EF Core migrations
    ├── Models/           # Domain entities
    └── Services/         # Business logic + Redis caching
tests/
└── ProductCatalogApi.Tests/
    └── ProductServiceTests.cs   # xUnit unit tests
```

## API Endpoints

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/api/products` | Get all products *(Redis cached, 5 min)* |
| GET | `/api/products/{id}` | Get product by ID *(Redis cached)* |
| POST | `/api/products` | Create product |
| PUT | `/api/products/{id}` | Update product |
| DELETE | `/api/products/{id}` | Delete product |

Swagger UI is available at `/swagger` when running locally.

## How Redis Caching Works

- `GET /api/products` and `GET /api/products/{id}` cache results in Redis for **5 minutes**
- Any `POST`, `PUT`, or `DELETE` **invalidates** the relevant cache keys
- Cache miss → hits SQL Server, stores result in Redis
- Cache hit → returns response directly without touching the DB

## Running Locally

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

### Steps

```bash
# 1. Pick a local SA password (not committed anywhere) and start SQL Server + Redis
export MSSQL_SA_PASSWORD='<your-local-password>'
docker compose up -d

# 2. Run the API
cd src/ProductCatalogApi
dotnet run
```

EF migrations run automatically on startup. Swagger will be at `https://localhost:5001/swagger`.

### Running Tests

```bash
dotnet test
```

## Configuration

`appsettings.json` connection strings:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ProductCatalogDb;Trusted_Connection=True;TrustServerCertificate=True;",
    "Redis": "localhost:6379"
  }
}
```

To use the Docker SQL Server, keep the password out of `appsettings.json` and set the connection string with user-secrets:

```bash
cd src/ProductCatalogApi
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" \
  "Server=localhost,1433;Database=ProductCatalogDb;User Id=sa;Password=$MSSQL_SA_PASSWORD;TrustServerCertificate=True;"
```

In CI or a container, use the environment variable `ConnectionStrings__DefaultConnection` instead.
