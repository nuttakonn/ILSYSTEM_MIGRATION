# Migration Plan: Legacy .NET 4.6 to .NET 9 Microservices

## Executive Summary
This document outlines the migration strategy for transitioning the legacy ILSystem (Installment Loan System) from a .NET Framework 4.6 monolith with DevExpress and Crystal Reports to a modern .NET 9 Microservices architecture with a React frontend.

## Goals
1.  **Preserve Business Logic**: 100% parity for existing workflows, validations, permissions, and report calculations.
2.  **Modernize Stack**: Move to .NET 9, React, Vite, TypeScript, and modern UI components.
3.  **Microservices Architecture**: Decouple the monolithic `BLL` and `ManageData` components into scalable domains.
4.  **Performance & Scalability**: Enhance application responsiveness using Redis, pagination, and asynchronous operations.
5.  **Maintainability**: Adopt Clean Architecture, DDD-lite principles, and comprehensive testing (Unit, Integration, E2E).

## Phased Approach

### Phase 1: Discovery & Analysis (Current)
-   [x] Analyze legacy solution structure (`ILSystem_UI_Existing`).
-   [x] Identify business domains (`ILNormal`, `Campaign`, `Note`, etc.).
-   [x] Identify database dependencies (AS400 DB2, MSSQL).
-   [x] Identify external integrations (SSO, AMLO, NCB, SMS, Hisun, CompanyBlacklist).
-   [x] Analyze `web.config` and UI framework usage (DevExpress v11.1).

### Phase 2: Architecture Design
-   [ ] Define Service Boundaries (see `service-boundaries.md`).
-   [ ] Design the API Gateway and BFF (Backend For Frontend) patterns.
-   [ ] Establish the infrastructure architecture (Docker, K8s).
-   [ ] Determine the Reporting Migration Strategy (evaluating FastReport / QuestPDF).

### Phase 3: Backend Migration
-   [ ] Setup core shared libraries (Building Blocks, Contracts, Exceptions).
-   [ ] Implement API Gateway (Ocelot / YARP).
-   [ ] Migrate Business Logic Layer (`BLL`) to respective microservices using MediatR and Clean Architecture.
-   [ ] Migrate Data Access Layer (`DAL`) using Dapper (for complex queries/AS400) and EF Core.
-   [ ] Implement JWT and SSO integration.
-   [ ] Refactor `web.config` variables into Environment-specific `appsettings.json` and Azure KeyVault / local secrets.

### Phase 4: Frontend Migration
-   [ ] Setup React + Vite + TypeScript monorepo structure.
-   [ ] Configure TailwindCSS, shadcn/ui, and TanStack Query.
-   [ ] Recreate the layout and routing (matching `ManageData/Home` and `Admin`).
-   [ ] Incrementally convert `.aspx` / DevExpress pages to React Components:
    -   `IL_CalculatorEIR`
    -   `IL_Key_IN_Step1`
    -   `IL_List_Interview`
    -   `IL_Normal_judgment`
-   [ ] Preserve all form validation logic strictly matching legacy `BLL` / Code-Behind.

### Phase 5: Reporting Migration
-   [ ] Extract SQL / Stored Procedures from legacy Crystal Reports (`.rpt`).
-   [ ] Convert report logic to new chosen framework.
-   [ ] Validate output formatting and data accuracy against legacy.

### Phase 6: Testing
-   [ ] Develop automated regression tests mimicking end-to-end legacy flows.
-   [ ] Establish unit tests for core domain logic (`ILNormal` calculations).
-   [ ] Perform User Acceptance Testing (UAT).

### Phase 7: Deployment & CI/CD
-   [ ] Dockerize all frontend and backend services.
-   [ ] Setup GitHub Actions / GitLab CI pipelines.
-   [ ] Create infrastructure-as-code (IaC) templates for target environments.
-   [ ] Formulate zero-downtime / safe-rollback deployment strategy.

## Rollback Strategy
During the transition period, the legacy system will remain operational. 
Database schemas will be strictly additive during the migration. If critical failures occur in the modern system:
1.  Traffic is routed back to the legacy IIS endpoints.
2.  Any new database states must be backwards-compatible with the AS400 / MSSQL instances.
