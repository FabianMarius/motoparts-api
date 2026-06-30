# MotoPartsApi — Magazin piese Yamaha XT600E

API REST de tip CRUD pentru gestionarea unui catalog de piese de motocicletă (focus pe **Yamaha XT600E**), construit cu ASP.NET Core și Entity Framework Core.

Proiect realizat în scop de învățare: demonstrează un flux complet backend — model → bază de date → API → testare → integrare continuă.

## Stack tehnologic

| Componentă | Tehnologie |
|---|---|
| Limbaj | C# (.NET 8) |
| Framework web | ASP.NET Core Web API |
| Acces date (ORM) | Entity Framework Core |
| Bază de date | SQLite (fișier local, fără server) |
| Testare | xUnit + EF Core InMemory |
| CI/CD | GitHub Actions |

## Entitatea `Part`

| Câmp | Tip | Descriere |
|---|---|---|
| `Id` | int | Cheie primară (auto-increment) |
| `Name` | string | Denumirea piesei |
| `PartNumber` | string | Codul piesei |
| `Category` | string | Categoria (Motor, Frâne, Transmisie...) |
| `Price` | decimal | Preț |
| `Stock` | int | Cantitate în stoc |
| `CompatibleModel` | string | Model compatibil (ex: XT600E) |
| `Description` | string | Descriere |

## Endpoint-uri (CRUD)

| Metodă | Rută | Descriere |
|---|---|---|
| GET | `/api/parts` | Listează toate piesele |
| GET | `/api/parts/{id}` | O singură piesă |
| POST | `/api/parts` | Adaugă o piesă |
| PUT | `/api/parts/{id}` | Modifică o piesă |
| DELETE | `/api/parts/{id}` | Șterge o piesă |

## Cum rulezi local

Cerințe: [.NET 8 SDK](https://dotnet.microsoft.com/download).

```bash
# 1. Creează baza de date (aplică migrările)
dotnet ef database update --project MotoPartsApi

# 2. Pornește API-ul
dotnet run --project MotoPartsApi

# API disponibil la http://localhost:5092
# Swagger UI la http://localhost:5092/swagger
```

Poți testa endpoint-urile cu fișierul `MotoPartsApi/MotoPartsApi.http` direct din VS Code.

## Cum rulezi testele

```bash
dotnet test
```

## Structura proiectului

```
CRUD/
├── MotoPartsApi/              # Proiectul principal (API)
│   ├── Models/Part.cs         # Entitatea
│   ├── Data/AppDbContext.cs   # Contextul EF Core + date seed
│   ├── Controllers/PartsController.cs  # Endpoint-urile CRUD
│   └── Migrations/            # Migrările EF Core
├── MotoPartsApi.Tests/        # Teste unitare (xUnit)
└── .github/workflows/ci.yml   # Pipeline CI/CD
```
