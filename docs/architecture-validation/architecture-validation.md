# Architecture Validation & Hardening

## Overview
This document serves as the final validation of the Phase 1 target architecture for the ILSystem Migration, incorporating constraints to avoid distributed transaction risks and tightly coupled failures.

## 1. Validated Target: The Modular Monolith (Phase 1)
Given the heavy reliance on synchronous API chains (SSO -> AMLO -> Hisun) and the unified transaction blocks in the legacy AS400 data access (`DABasis.cs`), a pure microservices approach is too risky for Phase 1. 

**Refined Architecture:**
Instead of 6 independent running APIs, we will deploy:
1.  **Gateway API** (YARP/Ocelot)
2.  **Identity Service** (IAM)
3.  **IL-Core-Service** (Modular Monolith encompassing Loan, Customer, Campaign, Approval, and Master Data).
4.  **Reporting Service** (Isolated due to massive dependency differences for PDF/Excel generation).

This minimizes network hops, simplifies database transaction scopes, and allows code to be structurally decoupled (Clean Architecture) while physically co-located.

## 2. Simplification Opportunities
-   **Eliminate ViewState**: By moving to React, the backend will be completely freed from managing page state. Memory overhead will drop dramatically.
-   **Consolidate Token Flows**: The legacy system uses distinct tokens for Notes, SMS, AMLO, and NCB. We can orchestrate these via a unified `ExternalIntegrationService` inside the Modular Monolith, rather than having the UI track multiple session tokens.

## 3. Detected Architecture Weaknesses
-   **Dynamic Library Lists (DB2)**: The legacy `GeneralLib` comma-separated list dictates AS400 environments. The new system must handle connection string mutations cleanly per request without poisoning the connection pool.
-   **External Dependency Cascades**: If `AmloAPI` or `HisunAPI` goes down, the legacy system hangs (`WebRequest` timeout defaults). The target architecture **must** implement Polly (IHttpClientBuilder) to enforce strict timeouts and fallback responses to prevent thread exhaustion.

## 4. Final Verification
-   [x] Microservice boundaries validated (Adjusted to Modular Monolith).
-   [x] Distributed transaction risks identified and mitigated by process grouping.
-   [x] Deployment strategy simplified.
-   [x] API communication verified as strictly stateless.

**The architecture is now hardened. The project is ready for Epic 1: Scaffolding.**