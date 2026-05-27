# External Integrations Map

## Overview
This document maps all external APIs and systems the legacy ILSystem communicates with, based on the analysis of `App_Code/Commons/Connect_*.cs` and `web.config`.

## Integrations Inventory

### 1. SSO & Identity Service
- **Type**: Internal REST API
- **Legacy Keys**: `SSOTokenServiceAPIURL`, `BuildToken`
- **Auth Method**: Basic Auth generating JWT Bearer Tokens (`BuildToken_Username`/`Password`).
- **Criticality**: High. Blocking dependency for all application access.
- **Dependency Direction**: Downstream.

### 2. General Data Center API
- **Type**: Internal REST API
- **Legacy Keys**: `GeneralDataCenterAPIURL`
- **Auth Method**: JWT Token (`General_role`, `General_issuerGen`).
- **Criticality**: Medium.
- **Dependency Direction**: Downstream.

### 3. AMLO API (Anti-Money Laundering)
- **Type**: External REST API
- **Legacy Keys**: `AmloAPIURL`
- **Auth Method**: JWT Token (`Amlo_role`, `Amlo_issuer`).
- **Criticality**: High. Required for compliance during Customer Key In / Judgment.
- **Dependency Direction**: Downstream.

### 4. NCB API (National Credit Bureau)
- **Type**: External REST API
- **Legacy Keys**: `NcbAPIURL`
- **Auth Method**: JWT Token (`Ncb_role`, `Ncb_issuer`).
- **Criticality**: High. Required for credit scoring.
- **Dependency Direction**: Downstream.

### 5. SMS Service API
- **Type**: Internal Notification API
- **Legacy Keys**: `SmsAPIURL`, `Sms_key`
- **Auth Method**: JWT Token + API Key.
- **Criticality**: Low. Asynchronous notification.
- **Dependency Direction**: Downstream.

### 6. Notes API
- **Type**: Internal Utility API
- **Legacy Keys**: `NoteAPIURL`
- **Auth Method**: JWT Token.
- **Criticality**: Medium. 
- **Dependency Direction**: Downstream.

### 7. Core Banking / Hisun
- **Type**: Enterprise Transaction System
- **Legacy Keys**: `hisunApi`
- **Auth Method**: JWT Token (`hisun_issuer: MiGr@te400`).
- **Criticality**: Critical. Ledger of record.
- **Dependency Direction**: Downstream.

### 8. Company Blacklist API
- **Type**: Internal Compliance API
- **Legacy Keys**: `apiCompanyBlacklist`
- **Auth Method**: JWT Token.
- **Criticality**: Medium.
- **Dependency Direction**: Downstream.

## Migration Strategy
- In Phase 1 (Modular Monolith), these integrations will be abstracted into dedicated Infrastructure clients (e.g., `AmloApiClient`, `HisunApiClient`) adhering to `IHttpClientFactory` patterns with Polly for **Retry** and **Circuit Breaker** policies to handle timeouts (currently missing in legacy `WebRequest.Create` usage).