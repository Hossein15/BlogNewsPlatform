# BlogNewsPlatform

Modular-monolith news and blogging platform using ASP.NET Core Razor Pages, .NET 10, EF Core, and SQL Server.

## Architecture
- Modular Monolith with DDD boundaries.
- Each module owns Domain, Application, and Infrastructure projects.
- Razor Pages depends on Application.Contracts, not repositories or DbContext.
- No CQRS, MediatR, or Unit of Work.

## Modules
- Identity
- News
- Blog
- Taxonomy
- Authors
- Media
- Publishing
- Comments
- Homepage
- Content
- Search
- SEO
- Newsletter
- Notifications
- Advertisement
- Analytics
- Audit

## Build
Requires .NET 10 SDK and SQL Server.

```powershell
dotnet restore .\BlogNewsPlatform.sln
dotnet build .\BlogNewsPlatform.sln
dotnet run --project .\src\Presentation\BlogNewsPlatform.Web\BlogNewsPlatform.Web.csproj
```

Initial architecture scaffold; feature-specific domain models, use cases, mappings, migrations, and UI are subsequent implementation work.
