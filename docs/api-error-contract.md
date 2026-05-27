# API Error Contract

## Overview
All microservices and the `il-core-service` monolith MUST conform to the RFC 7807 standard for returning errors. The `Gateway API` will pass these through to the frontend.

## Error Response Format (`ProblemDetails`)

```json
{
  "type": "https://api.ilsystem.local/errors/validation-failed",
  "title": "Validation Failed",
  "status": 400,
  "detail": "One or more validation errors occurred.",
  "instance": "/api/v1/loan/key-in",
  "traceId": "00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01",
  "errors": {
    "CitizenId": ["Citizen ID must be exactly 13 digits."],
    "Income": ["Monthly Income cannot be negative."]
  }
}
```

## Standard Status Codes
- `200 OK` - Query successful.
- `201 Created` - Command successfully created a resource.
- `204 No Content` - Command successful, no body returned.
- `400 Bad Request` - Validation failure (FluentValidation).
- `401 Unauthorized` - Missing or invalid JWT.
- `403 Forbidden` - Insufficient RBAC privileges.
- `404 Not Found` - Resource (Loan ID, Customer ID) does not exist.
- `409 Conflict` - Business rule violation (e.g., "Customer is currently blacklisted").
- `500 Internal Server Error` - Unhandled exceptions. Detailed stack traces must NOT be exposed in Production.
- `503 Service Unavailable` - Third-party timeout (e.g., Hisun / Amlo API).

## Implementation
- Implement via an `ExceptionHandlingMiddleware` inside the `BuildingBlocks` project.
- Map Domain Exceptions to `400` or `409`.
- Map Validation Exceptions directly to `ProblemDetails.errors`.