# Simplification Recommendations

While the architecture is sound, the following simplifications are recommended before proceeding to further business modules:

1. **Shared DTOs**: Consolidate common DTOs (e.g., Pagination metadata) into `Shared.Contracts` to avoid redefining `PaginatedList<T>` in every feature.
2. **Generic Repositories**: While Dapper is used directly, introducing a lightweight generic repository for simple CRUD operations (like Master Data) could reduce boilerplate SQL strings.
3. **Idempotency Middleware**: Abstract the `IdempotencyKey` check into a custom Action Filter or Middleware within `BuildingBlocks` to remove boilerplate from the financial command handlers.
4. **Mock Configurations**: Shift the registration of Mock Adapters behind a configuration flag (`UseMocks=true`) in `Program.cs` to seamlessly toggle real integrations.
