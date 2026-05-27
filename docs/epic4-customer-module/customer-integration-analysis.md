# Customer Integration Analysis

## External Systems
1. **AMLO (Anti-Money Laundering)**
   - Triggered upon customer profile save.
   - Handled via `IAmloService`.
   - Timeout: 5 seconds. Fails closed (if AMLO is down, customer cannot be created).

2. **Hisun (Core Banking)**
   - Triggered to sync customer CIF numbers.
   - Handled via `IHisunService`.
   - Timeout: 10 seconds. Fails open (CIF sync can be retried later, customer is still created in local DB2).

## Resiliency
- Both adapters must utilize the standard Polly resilience policies (Retry, Circuit Breaker) established in Epic 1.5.
- Correlation IDs must be passed to the external adapters for trace propagation.
