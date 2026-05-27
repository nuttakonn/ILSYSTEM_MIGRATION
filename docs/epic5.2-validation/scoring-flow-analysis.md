# Scoring Flow Analysis

## Legacy Implementation Overview
- **Execution**: Scoring was executed synchronously via a DB2 stored procedure `sp_CalculateCreditScore` when the user clicked "Evaluate" in WebForms.
- **Dependencies**: The SP relied on locally synced NCB data, internal payment history, and application inputs.
- **Hidden Logic**: The SP contained hardcoded multiplier weights and fast-reject conditions that were opaque to the application layer.

## Modernization Strategy
- **Rule Engine Abstraction**: Move logic out of DB2 into a C# based Rules Engine (e.g., using a Strategy pattern or a lightweight rules evaluator) in `ILCore.Domain.Services.Validation`.
- **Explainability**: The engine must return a `DecisionSnapshot` containing not just the final score, but the individual rule evaluations and points assigned.
- **Audit**: Snapshots are persisted to the database so that an underwriter can see exactly *why* a score was generated at that specific point in time.
