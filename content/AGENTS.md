# AGENTS.md

## Architecture

Use simple MVVM with responsibility-based folders.

- Views: Avalonia UI
- ViewModels: presentation logic, observable state, commands
- Models: shared data structures
- Services: application logic
- Infrastructure: persistence, configuration, filesystem, serialization

Keep `Program.cs` and `App.axaml.cs` small. Prefer clear local abstractions over broad architectural layers.

## Commands

```powershell
dotnet restore
dotnet build
dotnet test
dotnet csharpier check .
```

## Conventions

- Use async APIs for I/O.
- Do not block the UI thread.
- Log unexpected failures without secrets.
- Store user data under the app data directory.
