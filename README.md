# ILSystem Migration

Enterprise legacy migration project from .NET Framework 4.6 monolith into modern .NET 9 microservices architecture.

---

# Objectives

This project aims to modernize the existing ILSystem application while preserving all original business flows and operational behavior.

Key goals:

- migrate from .NET Framework 4.6 → .NET 9
- modernize legacy DevExpress UI
- replace Crystal Reports architecture
- separate frontend/backend repositories
- improve maintainability
- improve scalability
- improve performance
- improve developer experience
- support future cloud-native deployment

---

# Legacy Source

Existing project:

/Users/nuttakon/Documents/project/ILSystem_UI_Existing

---

# Migration Target

Target project:

/Users/nuttakon/Documents/project/ILSystem_Migration

---

# High-Level Architecture

## Frontend

- React
- Vite
- TypeScript
- TailwindCSS
- shadcn/ui

## Backend

- ASP.NET Core .NET 9
- Microservices
- CQRS
- MediatR
- Dapper
- Redis
- JWT Auth

## Infrastructure

- Docker
- NGINX
- Kubernetes-ready
- OpenTelemetry
- Serilog

---

# Repository Structure

```txt
ILSystem_Migration/
│
├── backend/
├── frontend/
├── database/
├── infra/
└── docs/