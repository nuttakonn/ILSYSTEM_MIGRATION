# Backend Architecture Guide

## Shared Foundation
- **BuildingBlocks**: Contains all cross-cutting concerns (Middleware, Resilience, Observability).
- **SharedKernel**: Contains domain-level shared logic.

## Middleware Pipeline Order
1. `CorrelationIdMiddleware`
2. `GlobalExceptionHandler`
3. Standard AspNetCore Middlewares (Routing, Auth).
4. `MapCustomHealthChecks`
