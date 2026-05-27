# Customer Transaction Analysis

## DB2 Legacy Behavior
- The legacy system used standard ADO.NET transactions.
- Customer creation spans multiple tables: `CUST_MAST`, `CUST_ADDR`, `CUST_OCCUP`, `CUST_RELATION`.
- **Failure Condition**: If saving the Occupation fails, the entire Customer record must roll back to avoid orphaned records.

## Modern Abstraction
- All write operations must be orchestrated within the `IUnitOfWork` or `IDb2TransactionScope` defined in `BuildingBlocks.Data`.
- Command handlers in `ILCore.Application` will inject the `IUnitOfWork` and call `BeginTransactionAsync()`, execute multiple repository calls, and then `CommitTransactionAsync()`.
- **Audit**: An audit trail record must be inserted within the same transaction scope before committing.
