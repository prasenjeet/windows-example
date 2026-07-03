# Cross-Platform .NET Core Container Example

A minimal ASP.NET Core 8.0 Web API that runs unchanged on **Linux containers** and
**Windows containers**. The app has no OS-specific code — it just reports back
which OS/architecture it's running on, so you can prove the same source builds
and runs both ways.

## Project layout

```
CrossPlatformApi.sln
src/CrossPlatformApi/
  CrossPlatformApi.csproj
  Program.cs              # minimal API: /, /api/info, /health
  Dockerfile.linux         # Linux container build (debian-slim based .NET images)
  Dockerfile.windows       # Windows container build (nanoserver based .NET images)
docker-compose.linux.yml
docker-compose.windows.yml
```

## Endpoints

| Route       | Description                                   |
|-------------|------------------------------------------------|
| `GET /`     | Machine name, OS description, architecture, .NET version |
| `GET /api/info` | Environment name, content root, processor count |
| `GET /health`   | Health check                              |

## Run locally with the .NET SDK

```bash
dotnet run --project src/CrossPlatformApi
# Browse http://localhost:5080/
```

## Run in a Linux container

Works on Linux hosts, macOS, WSL2, or Docker Desktop in **Linux container mode**.

```bash
docker build -f src/CrossPlatformApi/Dockerfile.linux -t cross-platform-api:linux src/CrossPlatformApi
docker run --rm -p 8080:8080 cross-platform-api:linux
# or: docker compose -f docker-compose.linux.yml up --build
```

Browse http://localhost:8080/ — `osDescription` will show a Linux/Debian string.

## Run in a Windows container

Requires a Windows host (Windows 10/11 Pro/Enterprise or Windows Server) with
Docker Desktop/Engine switched to **Windows container mode**.

```powershell
docker build -f src/CrossPlatformApi/Dockerfile.windows -t cross-platform-api:windows src/CrossPlatformApi
docker run --rm -p 8080:8080 cross-platform-api:windows
# or: docker compose -f docker-compose.windows.yml up --build
```

Browse http://localhost:8080/ — `osDescription` will show a Microsoft Windows string.

> **Note:** `Dockerfile.windows` uses the `ltsc2022` nanoserver tag. If your
> Windows host is on an older build, change the tag to `ltsc2019` (or whichever
> version matches your host's container isolation requirements) in both the
> `sdk` and `aspnet` base image lines.

## Why this works on both

- Targets `net8.0`, which ships official container base images for both Linux
  (`mcr.microsoft.com/dotnet/sdk` / `aspnet`) and Windows
  (`mcr.microsoft.com/dotnet/sdk:*-nanoserver-*` / `aspnet:*-nanoserver-*`).
- No P/Invoke, file-path separators, or OS-specific APIs in the app code.
- `InvariantGlobalization` is enabled so behavior doesn't depend on ICU/globalization
  data that differs between the two base image families.
- Each Dockerfile is a multi-stage build (SDK image to `dotnet publish`, then a
  slimmer runtime-only image to run), matched appropriately to Linux vs. Windows
  base images.

## Docker/Windows-container prerequisites checklist

- Linux containers: any Docker Engine/Desktop install (Linux, macOS, Windows+WSL2).
- Windows containers: Docker Desktop/Engine running on Windows, switched to
  Windows container mode (`Switch to Windows containers...` in Docker Desktop's
  tray menu, or `Set-Service -Name docker` config for Docker Engine on
  Windows Server), and a host OS version compatible with the base image tag used.
