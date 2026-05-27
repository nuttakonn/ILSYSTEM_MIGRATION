# Service Boundaries (Microservices)

Based on the analysis of the legacy codebase (`BLL` directories and `ManageData` workflows), the monolithic application will be decomposed into the following loosely-coupled microservices:

## 1. Identity & Access Management (IAM) Service
-   **Legacy Mapping**: `Admin`, `Authentication`, `web.config` SSO endpoints.
-   **Responsibilities**:
    -   SSO Integration and Token validation.
    -   Role-Based Access Control (RBAC) and Portal Permissions.
    -   User Authorizer validation.
-   **Dependencies**: Redis (Session), MS SQL Server.

## 2. Installment Loan (IL) Core Service
-   **Legacy Mapping**: `ILNormal`, `Process`, `Account`, `BLL/Integrate/ILE*`.
-   **Responsibilities**:
    -   Loan Origination (Key In).
    -   Interview and Judgment / Approval workflows (Kessai).
    -   EIR (Effective Interest Rate) Calculations.
    -   Interactions with Core Banking / Hisun.
-   **Dependencies**: AS400 DB2, Hisun API, NCB API.

## 3. Customer & Compliance Service
-   **Legacy Mapping**: `CompanyBlacklist`, `PEPsModel`, `Amlo API`, `Integrate/CSS*`.
-   **Responsibilities**:
    -   Customer Data verification.
    -   Anti-Money Laundering (AMLO) checks.
    -   Company Blacklist and PEPs validation.
-   **Dependencies**: AMLO API, CompanyBlacklist API, MSSQL.

## 4. Master Data Service
-   **Legacy Mapping**: `MasterSite`, `SelectBranch`, `Campaign`.
-   **Responsibilities**:
    -   Managing Branch data, Campaign rules, and static lookup tables.
    -   Providing cached lookup endpoints for the frontend.
-   **Dependencies**: MS SQL Server, Redis.

## 5. Notification & Note Service
-   **Legacy Mapping**: `Note`, `SMS_API`.
-   **Responsibilities**:
    -   Handling Customer Notes logic.
    -   Triggering SMS notifications asynchronously.
-   **Dependencies**: SMS API, Note API.

## 6. Reporting Service
-   **Legacy Mapping**: `Report`, `crystalreportviewers13`.
-   **Responsibilities**:
    -   Asynchronous generation of PDF/Excel documents.
    -   Executing complex read-only queries against AS400/MSSQL for reports.
-   **Dependencies**: AS400, MSSQL.

## 7. API Gateway (BFF)
-   **Responsibilities**:
    -   Single point of entry for the React frontend.
    -   Routing requests to appropriate microservices.
    -   Aggregating responses if necessary to optimize UI renders.