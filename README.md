
# DocFlow — Enterprise Document Approval & Workflow Automation

**Tech:** .NET 8, ASP.NET Core Web API, ASP.NET Core MVC (Razor), EF Core (SQLite), Hangfire (in-memory), xUnit

This is a scaffolded repository containing a minimal but complete DocFlow application you can run locally. It uses **SQLite** for a free local database.

## What is included
- `src/DocFlow.Api` — Web API (document endpoints, auth stub)
- `src/DocFlow.Web` — MVC frontend (Razor pages) using cookie auth
- `src/DocFlow.Application` — application layer (interfaces, DTOs)
- `src/DocFlow.Domain` — domain entities
- `src/DocFlow.Infrastructure` — EF Core DbContext, repositories, Hangfire setup
- `src/DocFlow.Tests` — xUnit sample tests
- `docker-compose.yml` — (optional) runs the app in a container
- `.github/workflows/ci.yml` — CI pipeline skeleton

## Quickstart (local)
1. Install [.NET 8 SDK](https://dotnet.microsoft.com).
2. From repo root:
```bash
cd src/DocFlow.Api
dotnet restore
dotnet build
cd ../DocFlow.Web
dotnet restore
dotnet build
```
3. To run API:
```bash
cd src/DocFlow.Api
dotnet run
# API Swagger: http://localhost:5000/swagger
```
4. To run Web (MVC):
```bash
cd src/DocFlow.Web
dotnet run
# Open http://localhost:5001
```

## Notes
- This scaffold is intentionally minimal but structured to be expanded into a production-ready app.
- SQLite is used for local development. For production swap to SQL Server/Postgres and update connection strings.
