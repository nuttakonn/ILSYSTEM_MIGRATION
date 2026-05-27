# Integration Adapter Guide

## Adapters
- **AMLO**: Validates customers against anti-money laundering blacklists.
- **NCB**: Fetches National Credit Bureau reports.
- **Hisun**: Interfaces with the core banking system for account details.

## Strategy
- **Stage 1 (Mock)**: Initial development uses mock implementations.
- **Stage 2 (Proxy)**: Calls legacy WCF/Web Services via the adapter.
- **Stage 3 (Native)**: Direct integration with external REST/gRPC APIs if available.
