# ADR 002: Dapper over Entity Framework

## Status
Accepted

## Context
The legacy system uses complex DB2 and SQL Server schemas with many stored procedures. High performance for financial queries and fine-grained control over SQL execution are paramount.

## Decision
We will use **Dapper** as the primary ORM/Data Access library instead of Entity Framework (EF) Core.

## Alternatives Considered
*   **EF Core**: Offers better productivity for simple CRUD but can introduce performance overhead and "magic" query generation that is hard to optimize for complex legacy DB2 joins.
*   **ADO.NET Raw**: Maximum control but high boilerplate and manually mapping result sets is error-prone.

## Consequences
*   **Positive**: Near-native SQL performance, easy integration with legacy stored procedures, explicit query control, lower memory footprint.
*   **Negative**: Manual SQL writing for all operations, no automatic migration generation (handled via SQL scripts).

## Tradeoffs
Trading EF Core's developer productivity (automatic mapping, LINQ providers) for performance and predictability in high-risk financial queries.

## Migration Impact
Allows for direct porting of legacy SQL and SP calls into the new architecture without complex EF mapping configurations.

## Operational Impact
Requires developers to have strong SQL skills. Database schema changes must be managed via explicit SQL migration scripts.

## Rollback Considerations
Switching to EF Core later would require a significant rewrite of the Infrastructure/Repository layer.
