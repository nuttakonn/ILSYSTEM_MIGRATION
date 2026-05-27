# JWT Claims Design

## Core Principles
Tokens must be kept lightweight to prevent header bloat. Only data required for immediate authentication and high-level routing/authorization should be included.

## Access Token Structure
```json
{
  "iss": "https://identity.ilsystem.local",
  "aud": "https://api.ilsystem.local",
  "sub": "user_id_12345",
  "jti": "unique_token_identifier",
  "exp": 1716249600,
  "iat": 1716248700,
  "preferred_username": "jdoe",
  "branch_id": "BRANCH-001",
  "roles": ["LoanOfficer", "BranchManager"]
}
```

## Omitted Data
- **Granular Permissions**: Due to potential size issues, specific action/screen permissions are NOT embedded directly in the token. They are resolved via the `IPermissionContext` backed by a Redis cache.
- **Session State**: Legacy session data is converted to stateless claims or persisted in temporary domain storage.

## Validation
- Downstream services validate the `iss` and `aud`.
- Services extract `sub` and `branch_id` to enforce data-level isolation.
