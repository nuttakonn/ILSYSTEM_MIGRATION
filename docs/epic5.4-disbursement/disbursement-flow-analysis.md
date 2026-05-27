# Disbursement Flow Analysis

## Legacy Implementation Overview
- **Execution**: Triggered manually by a branch manager in WebForms after the `Approved` state.
- **Process**: Executes a DB2 stored procedure (`sp_DisburseLoan`) which generates journal entries, updates the loan balance, and calls the Hisun Core Banking API via an integrated COM+/WCF component to wire funds.
- **Vulnerabilities**: If the connection to Hisun drops after DB2 commits but before Hisun acknowledges, the system enters an ambiguous state requiring manual DB patching.

## Modernization Strategy
- **Idempotency**: All disbursement requests require an Idempotency Key (e.g., UUID + ApplicationId). The backend checks if this key has already been processed.
- **State Machine**: Transition from `Approved` to `PendingDisbursement` -> `Disbursing` -> `Disbursed`.
- **Decoupling**: 
  1. Record the intent (Financial Journal) in `DB2` (status: Pending).
  2. Call Hisun via `IHisunService`.
  3. If Hisun succeeds, update journal and loan state to `Disbursed`.
  4. If Hisun timeouts, workflow remains `Disbursing`, and a background Reconciliation Job takes over to verify status.
