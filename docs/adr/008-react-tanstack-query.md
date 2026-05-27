# ADR 008: React + TanStack Query Frontend

## Status
Accepted

## Context
The legacy system uses ASP.NET WebForms with heavy ViewState and postbacks, resulting in a slow, non-responsive user experience.

## Decision
We will use **React** (Vite + TypeScript) with **TanStack Query** for server-state management.

## Alternatives Considered
*   **Angular**: Steep learning curve, more opinionated than needed for this migration.
*   **Next.js**: overkill for an internal admin system where SEO is not a factor.
*   **Plain React + useEffect**: Leads to complex, buggy synchronization and caching logic.

## Consequences
*   **Positive**: Modern UX, high responsiveness, automatic caching/refetching, type safety, component reusability.
*   **Negative**: Initial bundle size, client-side state complexity.

## Tradeoffs
Trading the familiarity of server-side rendering for a highly interactive, modern single-page application (SPA).

## Migration Impact
Complete rewrite of the UI layer. Requires mapping all WebForms pages to React features.

## Operational Impact
Requires modern frontend build pipelines (NPM/Vite).

## Rollback Considerations
Reverting to WebForms is impossible once business logic is decoupled from the ASPX lifecycle.
