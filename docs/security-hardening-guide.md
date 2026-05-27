# Security Hardening Guide

## General Policies
- All API endpoints are secure by default (`[Authorize]`). Exceptions must be explicitly marked with `[AllowAnonymous]`.
- Enforce HTTPS and HSTS strictly across all services.
- Never expose internal system details in `ProblemDetails` responses to the client.

## Token Security
- Implement short-lived Access Tokens and enforce Refresh Token rotation.
- Track refresh token families in Redis to detect and block token replay attacks.
- Ensure JWT signing keys are securely managed via a secret manager (e.g., Azure Key Vault, HashiCorp Vault), never hardcoded.

## Identity Service Hardening
- Implement rate limiting on the login and refresh endpoints to mitigate brute-force attacks.
- Log all failed login attempts with IP addresses for SIEM analysis.
- Validate the `Audience` and `Issuer` of all incoming JWTs globally via the `BuildingBlocks` middleware.
