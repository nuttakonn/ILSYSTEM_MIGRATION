# ADR 012: JWT + Policy Authorization

## Status
Accepted

## Context
Legacy authorization was based on Session-stored roles and hardcoded button-level checks. This is incompatible with a stateless microservices architecture.

## Decision
We will use **JWT (JSON Web Tokens)** for authentication and **Policy-based Authorization** for access control. Policies will map legacy "Permission Flags" to modern string-based requirements.

## Alternatives Considered
*   **Reference Tokens**: Requires a database lookup on every call, impacting performance.
*   **Role-only checks**: Too coarse-grained for complex screen-level permissions.

## Consequences
*   **Positive**: Stateless scaling, fine-grained control, centralized policy definitions, compatible with Zero-Trust.
*   **Negative**: Token size (if permissions are too numerous), requires secret management for signing keys.

## Tradeoffs
Trading some complexity in policy configuration for a robust, standard-based security model.

## Migration Impact
Legacy permission tables must be mapped to JWT claims or resolved via the `RedisPermissionContext`.

## Operational Impact
Requires secure management of JWT signing keys and token expiration/rotation policies.

## Rollback Considerations
Standard .NET security feature; easily adjusted by updating policy definitions.
