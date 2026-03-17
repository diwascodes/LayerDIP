# Layered Architecture + DIP Reference Project (.NET 8)

## What this project demonstrates

Layered Architecture where `IProductRepository` lives in the **Business layer** (not DataAccess).
This applies the Dependency Inversion Principle (D in SOLID) to Classic Layered Architecture.

## Dependency chain

```
Domain          ← no references (foundation)
Business        ← Domain only  (IProductRepository defined here)
DataAccess      ← Business + Domain  (implements IProductRepository)
Web             ← Business + DataAccess
```

## The key difference from Classic Layered Architecture

| | Classic Layered | This project |
|---|---|---|
| IProductRepository location | DataAccess | **Business** |
| Business.csproj references | DataAccess | **Domain only** |
| DataAccess.csproj references | Domain | **Business + Domain** |
| Swap database | Rebuild Business | **Business unchanged** |
| Unit test Business | Needs DB driver | **No DB driver needed** |

## What is still the same as Classic Layered Architecture

- ProductService has all CRUD in one class (no Use Cases / CQRS)
- Business rules live in the service, not in the entity
- Product entity has public setters (no enforcement)
- No Value Objects (Price is a raw decimal)
- No Domain Events
- No Result pattern

## Project structure

```
LayeredDIP/
├── LayeredDIP.Domain/
│   ├── Entities/BaseEntity.cs
│   ├── Entities/Product.cs          ← plain entity, public setters
│   └── Exceptions/BusinessException.cs
│
├── LayeredDIP.Business/             ← references Domain only
│   ├── Interfaces/
│   │   └── IProductRepository.cs   ← defined HERE (the DIP move)
│   ├── DTOs/ProductDto.cs
│   └── Services/ProductService.cs  ← all CRUD in one class
│
├── LayeredDIP.DataAccess/           ← references Business + Domain
│   ├── Context/AppDbContext.cs
│   └── Repositories/
│       └── ProductRepository.cs    ← implements Business.IProductRepository
│
└── LayeredDIP.Web/
    ├── Controllers/ProductsController.cs
    ├── Middleware/ExceptionMiddleware.cs
    ├── Program.cs
    └── appsettings.json
```

## Getting started

```bash
# Update connection string in appsettings.json then:
cd LayeredDIP.Web
dotnet ef migrations add InitialCreate --project ../LayeredDIP.DataAccess
dotnet ef database update --project ../LayeredDIP.DataAccess
dotnet run
# Swagger: https://localhost:{port}/swagger
```

## Swapping SQL Server for PostgreSQL

1. LayeredDIP.DataAccess.csproj — swap SqlServer package for Npgsql
2. Program.cs — change UseSqlServer to UseNpgsql
3. Business layer — zero changes needed
