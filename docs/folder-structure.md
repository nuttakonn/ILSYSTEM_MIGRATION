# Folder Structure

## Workspace Overview

```text
ILSystem_Migration/
├── backend/                  # .NET 9 Solution
│   ├── ILSystem.sln
│   ├── gateway-api/          # YARP API Gateway
│   ├── identity-service/     # SSO & Token Generation
│   ├── reporting-service/    # Isolated PDF/Excel Generation
│   ├── il-core-service/      # Modular Monolith
│   │   ├── ILCore.API/       # Minimal APIs & Controllers
│   │   ├── ILCore.Application/ # CQRS (MediatR), FluentValidation
│   │   ├── ILCore.Domain/    # Enterprise Logic, Entities
│   │   └── ILCore.Infrastructure/ # Dapper, DB2, External API Clients
│   ├── building-blocks/      # Cross-cutting concerns (Serilog, OpenTelemetry)
│   └── shared-kernel/        # Shared enums, ValueObjects
│
├── frontend/                 # React Workspace
│   ├── admin-web/            # Vite SPA (Pages, Routes, Hooks)
│   └── shared-ui/            # Reusable components (Tailwind, shadcn)
│
├── database/                 # SQL Scripts & Migrations
│
├── infra/                    # Docker, K8s, CI config
│   └── docker/
│
├── docs/                     # Architecture & Planning
│
└── .github/workflows/        # CI/CD Pipelines
```

## Architectural Enforcement
- `ILCore.Domain` must NOT reference `ILCore.Infrastructure`.
- Frontend `admin-web` can import from `shared-ui`, but not vice versa.
- `BuildingBlocks` is for technical scaffolding; `SharedKernel` is for business domain sharing.