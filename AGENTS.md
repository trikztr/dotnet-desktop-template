# AGENTS.md

## Repository Purpose

This repository is a `dotnet new` template package.

- Root files configure and package the template.
- `content/` contains the files copied into generated repositories.
- `.template.config/template.json` defines template metadata and replacements.

## Commands

```powershell
dotnet tool restore
dotnet csharpier check .
dotnet pack DotnetDesktopTemplate.slnx -c Release
```

## Verification

Before publishing changes, install the packed template locally, generate a sample app, then run formatting, build, tests, and publish verification in that sample.
