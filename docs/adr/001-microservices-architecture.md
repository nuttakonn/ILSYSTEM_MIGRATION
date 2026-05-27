# ADR 001: Microservices Architecture Strategy

## Status
Accepted

## Context
The legacy system is a .NET Framework 4.6 monolith with tightly coupled layers, making scaling, independent deployment, and modernization of specific modules difficult. The goal is to move to a modern, maintainable, and scalable architecture.

## Decision
We will adopt a **Microservices Architecture**. The system is decomposed into functional services (Identity, Master Data, IL Core, Workflow, Reporting, Notification, Gateway). Each service owns its logic and interacts via well-defined API contracts.

## Alternatives Considered
*   **Modular Monolith**: Easier to manage initially but carries the risk of eventual coupling drift and doesn't solve the scaling/deployment requirements as effectively as microservices for this specific enterprise scale.
*   **Layered Monolith (Modernized)**: Does not solve the fundamental agility and scalability issues of the legacy system.

## Consequences
*   **Positive**: Independent deployability, localized technology choices, clear service boundaries, improved fault isolation.
*   **Negative**: Increased operational complexity (service discovery, distributed tracing, network latency).

## Tradeoffs
Trading off the simplicity of a single deployment unit for the agility and scalability of independent services. Requires robust CI/CD and observability.

## Migration Impact
Enables incremental migration (Epic-by-Epic). We can modernize and deploy the Identity Service or Master Data without impacting the legacy core initially.

## Operational Impact
Requires Docker/Container orchestration. Monitoring becomes distributed rather than localized.

## Rollback Considerations
Rollback involves reverting a specific service version. Shared contracts must maintain backward compatibility to allow mixed-version environments.
