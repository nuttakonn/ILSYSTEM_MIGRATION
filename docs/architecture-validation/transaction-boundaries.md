# Transaction Boundaries & Consistency Risks

## Overview
Analyzing the legacy Data Access Layer (`DALMssql.cs` and `DABasis.cs`), the system employs explicit database transactions via `BeginTransaction()`.

## Identified Boundaries

### 1. MS SQL Server Transactions (`DALMssql.cs`)
- **Pattern**: `Sqltr = SqlCon.BeginTransaction();`
- **Usage**: Used for saving User configurations, logging, and metadata.
- **Risk**: Low. Standard ADO.NET transactional scopes.

### 2. AS400 Transactions (`DABasis.cs`)
- **Pattern**: `m_tr = m_iDB2Con.BeginTransaction();`
- **Usage**: Used for Core Installment Loan (IL) operations, Campaign updates, and Judgment recordings.
- **Risk**: Critical. This governs the core ledger integrity.

## Distributed Transaction Risks
The migration introduces a severe risk of Distributed Transactions if we immediately split the application into isolated microservices (e.g., separating Loan Origination from Customer Management), because the legacy system performed cross-domain updates within a single memory space.

### Why a Modular Monolith is Required for Phase 1:
- The legacy system lacks an Event Bus (Kafka/RabbitMQ). 
- Operations like `IL_Normal_judgment` likely update AS400 (Loan state), MS SQL (User actions), and call the Hisun API (Ledger) sequentially in the code-behind.
- If we split these into physical Microservices, a failure in the Hisun API call leaves the AS400 in an inconsistent state without a complex Saga or 2-Phase Commit coordinator.

## Phase 1 Architecture Constraint Enforcement
- **Strategy**: Deploy the `il-core-service` as a **Modular Monolith**.
- **Execution**: The `Customer`, `Campaign`, `Approval`, and `Loan` domains will reside as separate modules (namespaces/projects) but will be hosted inside a single executing process (`il-core-service`).
- **Benefit**: This allows the continuation of simple, single-process database transactions (wrapping DB2 and MSSQL connections in a single coordinated orchestrator request) without needing immediate eventual consistency patterns.