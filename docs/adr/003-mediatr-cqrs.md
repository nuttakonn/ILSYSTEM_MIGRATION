# ADR 003: MediatR CQRS Architecture

## Status
Accepted

## Context
The legacy BLL (Business Logic Layer) often mixed read and write concerns, leading to large, "god" classes that were hard to test and maintain.

## Decision
We will implement **CQRS (Command Query Responsibility Segregation)** using the **MediatR** library. Every action is either a `Command` (change state) or a `Query` (fetch data).

## Alternatives Considered
*   **Service-per-Entity**: Leads to bloated service classes as business rules grow.
*   **Standard Controller-to-Repository**: Lacks a clean way to inject cross-cutting concerns like validation and logging into specific business actions.

## Consequences
*   **Positive**: Single Responsibility Principle (SRP) enforcement, easy to add pipeline behaviors (validation, logging), highly testable units.
*   **Negative**: More files and classes (boilerplate), slight learning curve for developers new to the pattern.

## Tradeoffs
Trading minimal file count for high architectural clarity and isolation of business logic.

## Migration Impact
Legacy BLL methods are migrated into individual Command/Query handlers, making the migration atomic and easier to verify.

## Operational Impact
Enables granular tracing of specific business actions in logs/OpenTelemetry by handler name.

## Rollback Considerations
Pattern is standard in .NET 10; rollback to standard services would involve merging handlers back into unified classes.
