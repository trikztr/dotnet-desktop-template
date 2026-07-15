# DotnetDesktopTemplate

`dotnet new` template package for production-ready cross-platform Avalonia desktop applications.

## Install locally

```powershell
dotnet pack
dotnet new install .\bin\Release\DotnetDesktopTemplate.*.nupkg
```

## Create an app

```powershell
dotnet new dotnet-desktop-app -n MyCompany.MyApp --appTitle "My App"
cd MyCompany.MyApp
dotnet restore
dotnet build
dotnet test
```

## Template output

Generated repositories include:

- Avalonia desktop app targeting .NET 10
- MVVM with `CommunityToolkit.Mvvm`
- Generic Host, dependency injection, logging, and configuration
- JSON persistence abstraction with atomic writes
- xUnit tests
- Central Package Management
- CSharpier
- GitHub Actions CI
- docs, git hook, and project conventions

## Repository structure

This repository is not itself the generated app. It is a template package:

- `DotnetDesktopTemplate.csproj`: NuGet template package metadata.
- `content/`: files copied into new repositories.
- `content/.template.config/template.json`: template identity, symbols, replacements, and post-actions.
- root `README.md`, `CONTRIBUTING.md`, `AGENTS.md`: maintenance docs for this template package.

Keeping generated files under `content/` prevents package-maintenance files from being copied into new apps unless explicitly intended.

## License

MIT. See [LICENSE.md](LICENSE.md).

## Contributing and security

See [CONTRIBUTING.md](CONTRIBUTING.md) for the development workflow and [SECURITY.md](SECURITY.md) for private vulnerability reporting.
