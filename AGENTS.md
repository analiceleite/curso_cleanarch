# AGENTS.md

## Commands

- Build the app projects with `dotnet build .\CleanArchMvc.slnx`.
- Run tests with `dotnet test .\CleanArchMvc.Domain.Tests\CleanArchMvc.Domain.Tests.csproj`; the test project is not included in `CleanArchMvc.slnx`.
- Run one xUnit test with `dotnet test .\CleanArchMvc.Domain.Tests\CleanArchMvc.Domain.Tests.csproj --filter FullyQualifiedName~TestMethodName`.
- Run the MVC app with `dotnet run --project .\CleanArchMvc.WebUI\CleanArchMvc.WebUI.csproj`; launch profiles use `http://localhost:5054` and `https://localhost:7016`.

## Project Layout

- This is a .NET 10 solution; there is no `global.json`, so agents need a local SDK that supports `net11.0`.
- `CleanArchMvc.Domain` holds entities, repository interfaces, and domain validation exceptions; keep domain rules here.
- `CleanArchMvc.Application` references only `Domain`.
- `CleanArchMvc.Infra.Data` references only `Domain`.
- `CleanArchMvc.Infra.IoC` references `Domain`, `Application`, and `Infra.Data` for composition.
- `CleanArchMvc.WebUI` is the ASP.NET Core MVC entrypoint (`Program.cs`) and currently does not reference the other projects.

## Testing Notes

- Tests use xUnit, FluentAssertions, and coverlet collector.
- Existing tests intentionally pass `null` into non-nullable parameters to verify domain exceptions; expect nullable warnings during `dotnet test`.
