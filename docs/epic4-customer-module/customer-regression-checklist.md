# Customer Regression Checklist

## Pre-Flight
- [ ] Dependencies (BuildingBlocks, MasterData) are successfully referenced.
- [ ] Redis caching is available for permissions.

## Frontend Validation
- [ ] Customer Search grid loads data with server-side pagination.
- [ ] Clicking a customer routes to `/customers/:id`.
- [ ] Citizen ID checksum validation prevents invalid entry.
- [ ] Unauthorized users cannot see edit/create buttons.
- [ ] Address toggles (e.g., "Same as Registered") work correctly.

## Backend Validation
- [ ] `CreateCustomerCommand` executes within a single `IDb2TransactionScope`.
- [ ] Duplicate Citizen ID detection correctly returns a 409 Conflict.
- [ ] `IAmloService` mock adapter is correctly called during creation.
- [ ] Audit logs reflect the creation event with the correct `UserId` and `CorrelationId`.
- [ ] Global Exception Handler intercepts constraint violations securely.
