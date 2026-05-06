# Copilot Instructions

## Project Overview

**Holmes and Watson** is an agentic duo designed to investigate issues happening in a development environment. This is a .NET project running in a dev container.

## Dev Container

The dev container (`mcr.microsoft.com/devcontainers/dotnet:latest`) includes:
- Git
- GitHub CLI (`gh`)
- GitHub Copilot CLI (`copilot`)

Ports **5000** and **5001** are forwarded (standard ASP.NET Core HTTP/HTTPS ports).

`DOTNET_CLI_TELEMETRY_OPTOUT=true` is set in the container environment.

## Build, Test & Run

Once source code exists, standard .NET commands apply:

```bash
# Build
dotnet build

# Run tests
dotnet test

# Run a single test
dotnet test --filter "FullyQualifiedName~TestName"

# Run the application
dotnet run --project src/<ProjectName>
```

## Conventions

- `.gitignore` follows the standard .NET pattern — `bin/`, `obj/`, `artifacts/`, `.env`, and test result directories are excluded.
- Do not commit `.env` files; use environment variables or secrets management instead.
