# Coding Standards & Guidelines

## 1. Backend (.NET 9)
### Architecture
- **Strict Clean Architecture**: The `Domain` layer must have ZERO dependencies on external frameworks (no EF Core, no HttpClients, no Dapper).
- **CQRS**: Commands modify state (Create/Update/Delete). Queries read state. Commands and Queries are strictly separated using MediatR.
- **Validation**: All input validation must occur in the `Application` layer using `FluentValidation` before reaching the Domain.
- **Dependency Injection**: Services must be injected via interfaces. Concrete implementations reside in `Infrastructure`.

### Conventions
- **Naming**: `PascalCase` for classes/methods. `camelCase` for parameters. `_camelCase` for private readonly fields.
- **Async All The Way**: Use `async/await` for all I/O bound operations. Never use `.Result` or `.Wait()`.
- **API Responses**: Controllers must return standard `ProblemDetails` for errors. Use centralized exception handling middleware.

## 2. Frontend (React 18 + TypeScript)
### Architecture
- **Component Structure**: `admin-web` contains route-specific pages. Reusable UI components belong in `shared-ui`.
- **State Management**: 
  - `Zustand` for global UI state (Theme, Sidebar, Local Auth Context).
  - `TanStack Query` for all server state (fetching, caching, mutuating data).
- **Styling**: `TailwindCSS` using utility classes. `shadcn/ui` for accessible component primitives.

### Conventions
- **Types**: Use `type` over `interface` for props. Explicitly type all API responses.
- **Hooks**: Custom logic must be extracted into `useSomething` hooks.
- **Validation**: Forms must use `React Hook Form` backed by `Zod` schemas mirroring backend FluentValidation rules.