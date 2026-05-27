# Target Architecture Design

## Overview
The migrated ILSystem will transition from a legacy monolithic layered application to a modern Microservices architecture utilizing Clean Architecture principles. The backend will be powered by .NET 9, and the frontend will utilize React (TypeScript).

## System Context Diagram

```mermaid
graph TD;
    Client[Browser / SPA] --> |HTTPS| Gateway[API Gateway - YARP]
    Gateway --> AuthSvc[Auth / SSO Service]
    Gateway --> LoanSvc[Loan / IL Service]
    Gateway --> MasterSvc[Master Data Service]
    Gateway --> ReportSvc[Reporting Service]
    
    AuthSvc --> MSSQL[(MS SQL Server)]
    LoanSvc --> AS400[(AS400 DB2)]
    LoanSvc --> MSSQL
    MasterSvc --> MSSQL
    ReportSvc --> AS400

    LoanSvc --> Redis[(Redis Cache)]
    
    LoanSvc -.-> ExtAMLO[AMLO API]
    LoanSvc -.-> ExtNCB[NCB API]
    LoanSvc -.-> ExtHisun[Hisun API]
```

## Frontend Architecture
-   **Framework**: React 18+ with Vite
-   **Language**: TypeScript
-   **State Management**: Zustand (Global/UI State), TanStack Query (Server State)
-   **Styling & UI**: TailwindCSS, shadcn/ui, TanStack Table (replacing DevExpress GridView)
-   **Form Handling**: React Hook Form with Zod validation.

## Backend Architecture
Each Microservice will strictly adhere to **Clean Architecture**:
1.  **API Layer**: Minimal APIs / Controllers, handling HTTP requests and routing.
2.  **Application Layer**: CQRS pattern using MediatR. Contains use cases, DTOs, and FluentValidation rules.
3.  **Domain Layer**: Core enterprise logic, entities, value objects, and domain events. (No external dependencies).
4.  **Infrastructure Layer**: Data access (Dapper / EF Core), external API clients (AMLO, NCB, SMS), caching (Redis).

## Data Storage Strategy
-   **AS400 (DB2)**: Retained as the core transactional ledger to avoid breaking downstream legacy consumers. Accessed via IBM.Data.DB2.Core / Dapper.
-   **MS SQL Server**: Used for application-specific configurations, user management, and read-optimized models.
-   **Redis**: Distributed caching for tokens, session states, and static master data.

## Integration & Communication
-   **Synchronous**: HTTP/REST or gRPC between gateway and internal microservices.
-   **Asynchronous**: In the future, RabbitMQ or Kafka can be introduced for event-driven flows (e.g., triggering SMS or Report generation).

## Observability & Security
-   **Logging**: Serilog writing to ELK stack or Azure Application Insights.
-   **Tracing**: OpenTelemetry (OTLP) for distributed tracing across services.
-   **Security**: JWT Bearer tokens validated at the API Gateway. Secrets managed via Azure Key Vault / AWS Secrets Manager (No hardcoded configs).
