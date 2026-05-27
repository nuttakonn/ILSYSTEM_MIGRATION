# DB2 (AS400) Dependency Map

## Overview
The legacy application communicates heavily with an IBM AS400 DB2 database using the `IBM.Data.DB2.iSeries` provider. This document outlines the mapped usage discovered in `App_Code/DAL/DABasis.cs` and related data access classes.

## Connection Details
- **Provider**: `IBM.Data.DB2.iSeries`
- **Legacy String**: `DataSource={0};UserID={1};Password={2};DefaultCollection={3};LibraryList={3},*USRLIBL;`
- **Configuration Names**: `AS400DB01`, specific libraries defined in `GeneralLib` keys (e.g., `GNTEST`, `ILTEST`, `RLTEST`).

## Dependency Vectors

### 1. Legacy Library Architecture
The AS400 uses dynamic "Library Lists" (equivalent to schemas) injected at runtime via the `web.config` `GeneralLib` key. 
- **Risk**: Statically mapping a single DbContext in .NET 9 will fail. The DB2 connections must support multi-tenant/multi-library dynamic switching per request based on the user's branch or context.

### 2. `DABasis.cs` Transactions
- The legacy `DABasis.cs` controls DB2 transactions via `m_iDB2Con.BeginTransaction()`.
- **Behavior**: Commits and rollbacks are manually managed in the legacy business layer. 
- **Migration Action**: In .NET 9, Dapper combined with standard `IDbTransaction` will mimic this behavior perfectly, ensuring strict transactional boundaries remain intact.

### 3. Stored Procedures vs Dynamic SQL
- Initial scans indicate a mix of parameterized dynamic SQL and potential Stored Procedure calls.
- **Risk**: Hidden side-effects within DB2 RPG programs or Stored Procedures triggered by simple `UPDATE` statements. 

## Migration Recommendation
- **Constraint**: Do not attempt to migrate the AS400 database to MSSQL/PostgreSQL. The backend migration must only swap the data access library (from `iSeries` to `IBM.Data.DB2.Core`) while preserving the exact SQL dialect and transaction boundaries.