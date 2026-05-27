# Frontend Architecture Guide

## API Abstraction
- **Client**: Axios instance in `src/lib/api-client.ts`.
- **Interceptors**: 
  - Automatically injects Correlation ID.
  - Standardized error handling for `ProblemDetails`.

## Environment Validation
- Uses Zod in `src/config/env.ts`.
- Application fails fast if `VITE_API_BASE_URL` is missing.

## State Management
- **TanStack Query**: For all server-side data fetching.
- **Zustand**: For global client-side state.
