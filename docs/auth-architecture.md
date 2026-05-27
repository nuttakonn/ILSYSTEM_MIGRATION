# Authentication Architecture

## Overview
The platform uses a stateless, JWT-based authentication architecture to replace legacy ASP.NET Session state. The Identity Service acts as the central authority for issuing and refreshing tokens.

## Token Lifecycle
- **Access Token**: Short-lived (e.g., 15 minutes) JWT containing user identity, roles, and critical branch context.
- **Refresh Token**: Long-lived, opaque token stored securely (e.g., HTTP-only cookie or secure storage) and tracked in Redis to allow immediate revocation.

## Authentication Flow
1. Client submits credentials (or SSO token) to the Identity Service.
2. Identity Service validates credentials against the legacy database schema or SSO provider.
3. Identity Service resolves the user's legacy permissions and branch data.
4. Identity Service issues Access and Refresh tokens.
5. Client attaches the Access token to subsequent API requests via the `Authorization: Bearer` header.

## Authorization Flow
1. API Gateway passes the token to downstream microservices.
2. Microservices validate the token signature and expiration.
3. Policy-based authorization checks claims (e.g., `branch_id`, `permissions`) to allow/deny access.
4. If permissions are missing from the token (due to size limits), services query the Redis permission cache or Identity Service.
