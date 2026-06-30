# MotoPartsApi — Yamaha XT600E Parts Shop

A CRUD REST API for managing a catalog of motorcycle parts (focused on the **Yamaha XT600E**), built with ASP.NET Core and Entity Framework Core.

Built as a learning project: it demonstrates a complete backend flow — model → database → API → testing → continuous integration.

## Tech stack

| Component | Technology |
|---|---|
| Language | C# (.NET 8) |
| Web framework | ASP.NET Core Web API |
| Data access (ORM) | Entity Framework Core |
| Database | SQLite (local file, no server) |
| Testing | xUnit + EF Core InMemory |
| CI/CD | GitHub Actions |

## The `Part` entity

| Field | Type | Description |
|---|---|---|
| `Id` | int | Primary key (auto-increment) |
| `Name` | string | Part name |
| `PartNumber` | string | Part code |
| `Category` | string | Category (Engine, Brakes, Transmission...) |
| `Price` | decimal | Price |
| `Stock` | int | Quantity in stock |
| `CompatibleModel` | string | Compatible model (e.g. XT600E) |
| `Description` | string | Description |

## Endpoints (CRUD)

| Method | Route | Description |
|---|---|---|
| GET | `/api/parts` | List all parts |
| GET | `/api/parts/{id}` | Get a single part |
| POST | `/api/parts` | Add a part |
| PUT | `/api/parts/{id}` | Update a part |
| DELETE | `/api/parts/{id}` | Delete a part |

## Running locally

Requirements: [.NET 8 SDK](https://dotnet.microsoft.com/download).

```bash
# 1. Create the database (apply migrations)
dotnet ef database update --project MotoPartsApi

# 2. Start the API
dotnet run --project MotoPartsApi

# API available at http://localhost:5092
# Swagger UI at http://localhost:5092/swagger
```

You can test the endpoints using the `MotoPartsApi/MotoPartsApi.http` file directly in VS Code.

## Running the tests

```bash
dotnet test
```

## Project structure

```
CRUD/
├── MotoPartsApi/              # Main project (API)
│   ├── Models/Part.cs         # The entity
│   ├── Data/AppDbContext.cs   # EF Core context + seed data
│   ├── Controllers/PartsController.cs  # CRUD endpoints
│   └── Migrations/            # EF Core migrations
├── MotoPartsApi.Tests/        # Unit tests (xUnit)
└── .github/workflows/ci.yml   # CI/CD pipeline
```

## License

This project is licensed under the MIT License — see the [LICENSE](LICENSE) file for details.
