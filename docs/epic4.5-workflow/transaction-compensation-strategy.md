# Transaction Compensation Strategy

## The Challenge
Workflow transitions often involve multiple steps across different services or legacy systems (DB2, SQL Server, External APIs). 

## Compensation Boundaries
1. **Atomic DB2 Steps**: Handled via `IDb2TransactionScope`. If the DB update fails, the transition fails entirely.
2. **External Integration Rollback**:
   - **Hisun CIF Sync**: If the local DB2 update succeeds but Hisun sync fails, a retry job is queued.
   - **NCB Inquiry**: If the state moves to `PendingNCB` but the external NCB call times out, the workflow stays in `Submitted` with a "Retry Required" flag.

## Rules
- **Never partial states**: A workflow must never be left in a "half-moved" state in the database.
- **Idempotency**: All transition commands must be idempotent to allow safe retries from the frontend or worker jobs.
