# ADR 014: DB2 Transaction Abstraction

## Status
Accepted

## Context
The system must ensure that complex operations spanning multiple DB2 tables remain atomic, matching legacy transactional behavior.

## Decision
We will use an **IDb2TransactionScope** abstraction in `BuildingBlocks`. This wraps the underlying `IDbTransaction` and ensures that handlers don't need to depend on specific DB drivers.

## Alternatives Considered
*   **EF Core Transaction Management**: Requires using EF Core, which was rejected in ADR 002.
*   **Ambient `TransactionScope`**: Poor performance and support in some .NET Core DB drivers.

## Consequences
*   **Positive**: Clean separation of concerns, guaranteed rollback on failure, driver-agnostic business logic.
*   **Negative**: Requires manual injection and explicit commit calls in handlers.

## Tradeoffs
Trading automatic transaction management for explicit, reliable, and performance-optimized control.

## Migration Impact
Handlers must follow the `using var scope = transactionScope...` pattern to ensure safety.

## Operational Impact
Reduces risk of orphaned records in legacy DB2 tables.

## Rollback Considerations
The abstraction is lightweight; changing the underlying implementation is easy as long as the interface is maintained.
