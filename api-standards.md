# API Standards

## Error Contract
- All services MUST return `ProblemDetails` (RFC 7807).
- Error types must be URI-based (e.g., `https://api.ilsystem.local/errors/validation-failed`).

## Versioning
- **URL Segment**: `/api/v1/...`
- **Header**: `X-Api-Version: 1.0`
- Default version is 1.0.

## Naming Conventions
- Resources: Plural nouns (e.g., `/api/v1/loans`).
- Operations: Standard HTTP methods (GET, POST, PUT, DELETE).
- Attributes: camelCase in JSON.
