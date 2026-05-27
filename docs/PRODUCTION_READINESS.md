# PRODUCTION READINESS CHECKLIST

## 1. Core Infrastructure & Deployment
- [ ] **Container Orchestration**: Production-grade K8s or high-availability Docker Swarm configured.
- [ ] **Resource Limits**: CPU/Memory limits and quotas defined based on load testing results.
- [ ] **Secret Management**: All production secrets (DB2 creds, JWT keys, API keys) moved to secure vault (e.g., HashiCorp Vault or Azure Key Vault).
- [ ] **CI/CD Pipelines**: Automated deployment with integrated smoke tests and "Stop-the-world" failure conditions.
- [ ] **Rollback Strategy**: Blue/Green or Canary deployment verified with automated rollback on health check failure.

## 2. Database & Data Integrity
- [ ] **DB2 Optimization**: Connection pooling and dead-lock monitoring configured for production loads.
- [ ] **SQL Server Stabilization**: Identity Service and Master Data DBs configured with automated backups and point-in-time recovery.
- [ ] **Reconciliation Jobs**: Background workers for resolving "Unknown" states verified and scheduled.
- [ ] **Immutable Audit**: Verification that `FinancialJournals` cannot be updated via application-level accounts.

## 3. External Integrations
- [ ] **Circuit Breakers**: Thresholds for AMLO, Hisun, and NCB integrations tuned for production latency.
- [ ] **Certificate Management**: Production SSL/TLS certificates and mutual-auth (mTLS) for Hisun verified.
- [ ] **Firewall/Connectivity**: Whitelisting for all external endpoints confirmed across all production VPCs.

## 4. Observability & Monitoring
- [ ] **Centralized Logging**: Serilog shipping to ELK or Loki with retention policies matching regulatory requirements.
- [ ] **Distributed Tracing**: OpenTelemetry collector verified; span sampling rate adjusted for production volume.
- [ ] **Alerting**: Critical alerts (5xx spikes, DB2 connection failure, high SLA breach) configured with paging integration.
- [ ] **Dashboards**: System health, financial integrity, and business workflow dashboards operational.

## 5. Reporting & Regulatory
- [ ] **Equivalence Testing**: 100% financial total match between legacy Crystal and modern QuestPDF/FastReport outputs.
- [ ] **Font/Locale**: Verification of Thai font rendering and BE date formatting in production containers.
- [ ] **Storage**: `IStorageService` (S3/MinIO) configured with production-grade redundancy and encryption at rest.

## 6. Security
- [ ] **Penetration Testing**: Static and dynamic analysis (SAST/DAST) performed on Gateway and individual APIs.
- [ ] **Rate Limiting**: Configured at Gateway to prevent DDoS and brute-force on Identity endpoints.
- [ ] **Audit Trail**: Verification that user actions (Logins, Approvals, Repayments) are capture correctly in the audit tables.
