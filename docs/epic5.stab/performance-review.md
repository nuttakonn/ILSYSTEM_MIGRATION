# Performance Review

## Data Access
- **Dapper**: Usage of Dapper for repositories (`CustomerRepository`, `LoanRepository`, etc.) avoids the overhead of complex ORM change-tracking, ensuring high-throughput DB2 queries.
- **N+1 Queries**: Current implementations use standard single-query fetching or optimized counts + pagination. No N+1 query risks identified in the current read models.

## API & Network
- **Serialization**: Utilizes default, highly-optimized `.NET 10` `System.Text.Json` serialization in Minimal APIs.
- **Frontend Over-fetching**: TanStack Query is configured with strict query keys and DTOs that limit payload sizes to exactly what the UI needs (e.g., `CustomerDto` vs full Entity).

## Optimizations Recommended for Prod
- Ensure connection pooling is aggressively configured for DB2/SQL Server.
- Implement Redis caching for read-heavy, low-churn master data (e.g., Provinces) to reduce database load.
