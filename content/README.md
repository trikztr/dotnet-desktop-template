# Company.DesktopApp

Cross-platform desktop application built with .NET 10 and Avalonia.

## Setup

```powershell
dotnet restore
dotnet tool restore
```

## Run

```powershell
dotnet run --project src/DesktopApp/DesktopApp.csproj
```

## Verify

```powershell
dotnet csharpier check .
dotnet build
dotnet test
```

## Publish

```powershell
dotnet publish src/DesktopApp/DesktopApp.csproj -c Release -r win-x64 --self-contained true
dotnet publish src/DesktopApp/DesktopApp.csproj -c Release -r linux-x64 --self-contained true
dotnet publish src/DesktopApp/DesktopApp.csproj -c Release -r osx-x64 --self-contained true
dotnet publish src/DesktopApp/DesktopApp.csproj -c Release -r osx-arm64 --self-contained true
```

## Structure

- `src/DesktopApp/Views` and `ViewModels`: UI and presentation logic
- `src/DesktopApp/Models`: shared data structures
- `src/DesktopApp/Services`: application logic
- `src/DesktopApp/Infrastructure`: persistence, configuration, serialization, and platform concerns
- `tests`: xUnit tests
- `docs`: project documentation
