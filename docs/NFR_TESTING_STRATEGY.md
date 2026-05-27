# NON-FUNCTIONAL REQUIREMENT (NFR) TESTING STRATEGY

## 1. Performance & Load Testing
*   **Target**: 500 concurrent users (Branch Staff) + 5,000 automated background requests/min.
*   **Gateway (YARP)**: Verify routing overhead is < 10ms.
*   **Latency**: 95th percentile response time for Search < 500ms; for Command processing < 2s.
*   **Stress Test**: Force service failure under 200% load; verify Circuit Breaker tripping and graceful degradation.

## 2. Resilience & Failover Testing
*   **Database Failover**: Simulate SQL Server / DB2 cluster failover; verify `IDb2TransactionScope` correctly handles retry or clean failure.
*   **Network Partition**: Interrupt connection to `IdentityService`; verify downstream services use cached permissions (if valid) or fail securely.
*   **Integration Timeout**: Inject 30s latency into `IHisunService` mock; verify `FinancialJournal` enters `Unknown` state and Reconciliation job picks it up.

## 3. Concurrency Testing
*   **Duplicate Submissions**: Hammer the `DisburseLoan` endpoint with identical `IdempotencyKey` in parallel; verify only ONE `FinancialJournal` is created.
*   **Workflow Conflict**: Two users attempting to Approve the same loan simultaneously; verify `ConcurrencyToken` results in `409 Conflict` for the second user.

## 4. Reporting Equivalence Testing
*   **Dataset**: Run 1,000 random legacy loan records through both Crystal (Legacy) and QuestPDF (Modern).
*   **Validation**: automated CSV comparison of totals (Principal, Interest, Penalties).
*   **Visual Check**: Human-in-the-loop verification of 50 complex contracts to ensure tone marks and Thai vowels are correctly positioned.

## 5. Security Validation
*   **Token Expiry**: Verify frontend silent-refresh flow triggers exactly at 15 mins.
*   **Permission Bypass**: Direct API calls to `ILCore` without valid `action:loan:disburse` claim must return `403 Forbidden`.
*   **Logging PII**: Scan logs for Citizen IDs or passwords to ensure masking logic is operational.

## 6. Disaster Recovery (DR)
*   **RTO (Recovery Time Objective)**: < 4 hours.
*   **RPO (Recovery Point Objective)**: < 1 hour.
*   **Validation**: Perform full system restore from backups in an isolated staging environment.
