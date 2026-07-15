# Contributing

Participation is governed by [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md).

Use GitHub issues for bugs and feature requests. Report vulnerabilities privately as described in [SECURITY.md](SECURITY.md).

## Verification

Run relevant checks before committing:

```powershell
dotnet tool restore
dotnet csharpier check .
dotnet pack DotnetDesktopTemplate.slnx -c Release
```

For end-to-end template verification:

```powershell
dotnet new install .\bin\Release\DotnetDesktopTemplate.0.1.0.nupkg --force
$tmp = Join-Path $env:TEMP "dotnet-desktop-template-check"
dotnet new dotnet-desktop-app -n Acme.SampleApp --appTitle "Sample App" -o $tmp --force
dotnet csharpier check $tmp
dotnet build "$tmp\Acme.SampleApp.slnx"
dotnet test "$tmp\Acme.SampleApp.slnx" --no-build
```

GitHub Actions runs formatting, pack, template install, sample generation, build, tests, and publish verification.

## Documentation

Update `README.md` when changing template usage or repository structure.

