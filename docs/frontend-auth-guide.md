# Frontend Auth Guide

## Architecture
The frontend handles authentication entirely statelessly using JWTs, moving away from legacy cookie-based sessions.

## State Management
- **Zustand Auth Store**: Manages `isAuthenticated`, user profile data, and roles.
- **Token Storage**:
  - Access Token: Stored in memory or a secure cookie.
  - Refresh Token: MUST be stored in an `HttpOnly` cookie to mitigate XSS attacks.

## API Interceptors
The Axios client automatically handles token lifecycle:
1. Attaches `Authorization: Bearer <token>` to outbound requests.
2. Detects `401 Unauthorized` responses.
3. Attempts silent refresh using the Refresh Token endpoint.
4. Retries the original request or redirects to the login page.

## Permission Guards
UI components and React Router routes use a unified authorization abstraction:
```tsx
<RequirePermission policy="action:loan:approve">
  <Button onClick={handleApprove}>Approve Loan</Button>
</RequirePermission>
```
