# ADR 010: Reporting Read-Model Architecture

## Status
Accepted

## Context
Running complex analytical queries directly against normalized transactional tables (`LOAN_MAST`, `CUST_MAST`) can cause row locking and performance degradation during peak hours.

## Decision
We will implement a **Reporting Read-Model**. Analytical reports will query flattened, read-optimized views or materialized tables rather than the primary transactional schema.

## Alternatives Considered
*   **Query Transactions Directly**: Leads to performance bottlenecks and locking issues.
*   **Full Event Sourcing**: Too complex for the current legacy database state.

## Consequences
*   **Positive**: High-performance reporting, zero impact on transaction throughput, simplified query logic.
*   **Negative**: Eventual consistency (if using materialized tables), data redundancy.

## Tradeoffs
Trading real-time analytical accuracy (by seconds/minutes) for transactional stability and reporting speed.

## Migration Impact
Requires creating and maintaining specialized reporting views in DB2/SQL Server.

## Operational Impact
Enables the use of read-only database replicas for reporting traffic.

## Rollback Considerations
Switching back to transactional queries is always possible but will impact performance.
