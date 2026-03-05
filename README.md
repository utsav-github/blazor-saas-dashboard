# ProjectManagement SaaS Demo (Local)

Demo SaaS-style **project management dashboard** showing a realistic architecture:

- **.NET 8**
- **ASP.NET Core Web API** (JWT auth)
- **Blazor Server** dashboard UI (Bootstrap + Chart.js)
- **Entity Framework Core** + **SQL Server LocalDB**
- Clean architecture: `Domain`, `Application`, `Infrastructure`, `API`, `Web`

## Quick start

### 1) Build

```bash
dotnet build .\ProjectManagement.sln
```

### 2) Run the API

```bash
dotnet run --project .\src\ProjectManagement.API\ProjectManagement.API.csproj
```

- Swagger: `https://localhost:7100/swagger`
- The API auto-runs EF migrations and seeds sample data into LocalDB on startup.

### 3) Run the Blazor Server UI

```bash
dotnet run --project .\src\ProjectManagement.Web\ProjectManagement.Web.csproj
```

- UI: `https://localhost:7200`

## Seeded demo accounts

- **Admin**: `alice@demo.com` / `Admin@123`
- **User**: `bob@demo.com` / `User@123`

## What’s included

### API endpoints

- **Auth**
  - `POST /api/auth/login`
  - `POST /api/auth/register`
- **Projects** (JWT required)
  - `GET /api/projects`
  - `GET /api/projects/{id}`
  - `POST /api/projects`
  - `PUT /api/projects/{id}`
  - `DELETE /api/projects/{id}`
- **Users**
  - `GET /api/users` (JWT required)
  - `POST /api/users` (**Admin** only)

### Blazor pages

- `/login` (stores JWT)
- `/dashboard` (counts + Chart.js charts)
- `/projects` (CRUD)
- `/users` (Admin only: create users + roles)

## Notes

- Uses **SQL Server LocalDB** connection string in `src/ProjectManagement.API/appsettings.json`.
- If HTTPS dev cert isn’t trusted, run:

```bash
dotnet dev-certs https --trust
```

