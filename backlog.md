# Migration Backlog

## Epic 1: Project Scaffolding & Infrastructure
- [ ] Task: Initialize `/backend` .NET 9 solution structure (Gateway, Shared, Microservices).
- [ ] Task: Initialize `/frontend` React + Vite + TS structure with TailwindCSS.
- [ ] Task: Setup Docker Compose for local SQL Server and Redis.
- [ ] Task: Create robust `.env` and `appsettings.json` mapping for all legacy `web.config` keys.

## Epic 2: IAM & Security Integration
- [ ] Task: Implement API Gateway (YARP).
- [ ] Task: Develop Auth Service to handle legacy token exchange (`SSOTokenServiceAPIURL`).
- [ ] Task: Implement JWT Middleware for microservices.
- [ ] Task: Set up simulated Login screen for development based on `AuthMenuAPI`.

## Epic 3: Core Domain Extraction (`ILNormal`)
- [ ] Task: Reverse-engineer `IL_CalculatorEIR.aspx.cs` logic into `LoanService` Domain.
- [ ] Task: Write comprehensive Unit Tests asserting EIR calculations match legacy output.
- [ ] Task: Migrate `IL_Key_IN_Step1` API endpoints.
- [ ] Task: Migrate `IL_Normal_judgment` API endpoints.
- [ ] Task: Refactor AS400 queries (`DALAs400.cs`) related to IL workflows into Infrastructure layer.

## Epic 4: Frontend Implementation (Phase 1)
- [ ] Task: Setup React Router and Base Layout mirroring the legacy Master Page.
- [ ] Task: Build reusable UI components (Grid, Calendar, Forms) substituting DevExpress.
- [ ] Task: Implement the `IL Key In` multi-step form with React Hook Form + Zod.
- [ ] Task: Implement the `IL List Interview` data table.
- [ ] Task: Integrate frontend with Auth Service and Loan Service APIs.

## Epic 5: Third-Party & Master Data Integration
- [ ] Task: Create `MasterDataService` to serve Dropdowns (Branch, Campaign).
- [ ] Task: Migrate `Amlo API` and `CompanyBlacklist` checks into Customer Service.
- [ ] Task: Migrate `SMS API` integration.
- [ ] Task: Migrate Core Banking `Hisun API` transactional calls.

## Epic 6: Reporting Migration
- [ ] Task: Audit all `.rpt` files in `crystalreportviewers13` / source.
- [ ] Task: Evaluate and select target reporting framework.
- [ ] Task: Recreate Top 5 most critical business reports.
- [ ] Task: Establish PDF export API endpoints.

## Epic 7: E2E Validation & Regression
- [ ] Task: Write integration tests for full Loan Origination flow.
- [ ] Task: Compare DB state mutations between legacy system execution and new system execution.
- [ ] Task: Perform UAT session with business owners.