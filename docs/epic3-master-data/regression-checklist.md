# Regression Checklist: Master Data

## Pre-Flight
- [ ] Endpoints reachable via YARP Gateway.
- [ ] Swagger UI correctly documents the Province schema.

## Frontend Validation
- [ ] TanStack Table loads data and correctly maps columns.
- [ ] Pagination controls work correctly.
- [ ] React Hook Form displays validation errors for missing Code/NameTh.
- [ ] Unauthorized users cannot see the "Add New" button.

## Backend Validation
- [ ] Dapper query successfully fetches data from the underlying data store.
- [ ] GlobalExceptionHandler catches validation exceptions and returns `400 ProblemDetails`.
- [ ] OpenTelemetry traces show the DB query execution time.
- [ ] Serilog logs record the Creation/Update events with `CorrelationId`.
