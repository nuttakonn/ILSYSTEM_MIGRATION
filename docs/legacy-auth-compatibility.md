# Legacy Auth Compatibility

## The Challenge
The legacy system relied heavily on `HttpContext.Current.Session` to store user profiles, active branches, and temporary workflow state. The modern architecture is strictly stateless.

## Compatibility Bridge
1. **ICurrentUser**: The `BuildingBlocks` layer provides an `ICurrentUser` interface.
2. **JWT Claims**: Legacy session keys like `Session["BranchId"]` are mapped directly to standard JWT claims (e.g., `branch_id`).
3. **Session-to-Token Migration**: During the transitional phase, if legacy web forms need to interact with modern APIs, an intermediate adapter (or a shared Redis session store) might be employed to translate legacy auth cookies into temporary JWTs.

## Mock Auth Support
For development and safe migration testing, the Identity Service supports a "Mock Mode" (configurable via `appsettings.json`) that bypasses actual credential checks and returns deterministic, pre-configured JWTs for specific test roles (e.g., `MockAdmin`, `MockLoanOfficer`).
