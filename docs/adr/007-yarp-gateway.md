# ADR 007: YARP Gateway Strategy

## Status
Accepted

## Context
A microservices architecture requires a single entry point for the frontend to simplify authentication, CORS, and service discovery.

## Decision
We will use **YARP (Yet Another Reverse Proxy)** as our API Gateway. It is a highly customizable .NET library that allows for programmatic routing and middleware integration.

## Alternatives Considered
*   **Ocelot**: Popular but less performant and customizable than YARP for .NET 10.
*   **Nginx/HAProxy**: Robust but lacks deep integration with the .NET authentication and configuration ecosystem.

## Consequences
*   **Positive**: Unified auth/authorization, centralized logging/tracing entry, easy service abstraction, high performance.
*   **Negative**: Single point of failure (mitigated via high availability).

## Tradeoffs
Trading the simplicity of direct service calls for a controlled, secure, and observable entry point.

## Migration Impact
Simplifies frontend deployment by providing a single `API_BASE_URL` for all services.

## Operational Impact
The Gateway becomes the critical path for all traffic; requires rigorous health monitoring.

## Rollback Considerations
Switching gateways would involve reconfiguring routing but wouldn't impact internal service logic.
