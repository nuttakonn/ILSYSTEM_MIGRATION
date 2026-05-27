# SSO Token Lifecycle

## 1. Integration Analysis
*   **Protocol**: OpenID Connect (OIDC).
*   **Provider**: Internal Enterprise AD / Keycloak.
*   **Token Expiry**: 15 minutes (Access), 8 hours (Refresh).

## 2. Lifecycle Mapping
*   **Login**: Maps AD Groups to internal Role Claims.
*   **Branch Binding**: User `BranchID` fetched from AD metadata and injected into JWT.

## 3. Duplicate Login Handling
*   Enforce single session per user via Redis. New login invalidates previous refresh tokens.
