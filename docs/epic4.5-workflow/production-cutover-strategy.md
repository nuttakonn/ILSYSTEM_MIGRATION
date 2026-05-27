# Production Cutover Strategy

## Coexistence
During migration, some applications will reside in the legacy system while new ones start in the modern system.

## Strategy: Side-by-Side
1. **Legacy Capture**: Legacy applications finish their lifecycle in the WebForms system.
2. **New Capture**: All new applications starting after `CutoverDate` are created via the modern React frontend and `Workflow.API`.
3. **Data Bridge**: The `Workflow.API` can read legacy status codes from the DB2 `LOAN_MAST` table to provide a unified "History" view if required.

## Rollback
- If a critical bug is found in the modern workflow, the `CutoverDate` can be moved forward, and new applications can temporarily revert to the legacy screens.
