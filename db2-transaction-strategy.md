# DB2 Transaction Strategy

## Transaction Boundaries
- All DB2 operations MUST be wrapped in `IDb2TransactionScope` or `IUnitOfWork`.
- **Isolation Level**: Must match legacy system (usually `ReadCommitted` or `RepeatableRead` depending on the specific flow).

## Rollback Compatibility
- In case of failure, the compatibility layer MUST ensure that the DB2 transaction is rolled back completely.
- Distributed transactions (2PC) should be avoided; prefer Sagas for cross-service consistency if needed in the future.

## Implementation Notes
- Uses Dapper for lightweight, high-performance compatibility.
- ADO.NET `IDbTransaction` is the primary underlying mechanism.
