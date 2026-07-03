# Publishing

Publish self-contained builds for target platforms:

```powershell
dotnet publish src/DesktopApp/DesktopApp.csproj -c Release -r win-x64 --self-contained true
dotnet publish src/DesktopApp/DesktopApp.csproj -c Release -r linux-x64 --self-contained true
dotnet publish src/DesktopApp/DesktopApp.csproj -c Release -r osx-x64 --self-contained true
dotnet publish src/DesktopApp/DesktopApp.csproj -c Release -r osx-arm64 --self-contained true
```

Avoid trimming unless the app has been tested with trimming enabled.
