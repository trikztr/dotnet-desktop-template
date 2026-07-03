# Contributing

## Workflow

1. Create a branch.
2. Make focused changes.
3. Run formatting, build, and tests.
4. Update docs when behavior, setup, architecture, or publishing changes.

## Commands

```powershell
dotnet tool restore
dotnet csharpier format .
dotnet build
dotnet test
```

## Git Hooks

```powershell
git config core.hooksPath .githooks
```
