# Compatibility Layer Guide

## Overview
The Compatibility Layer acts as an Anti-Corruption Layer (ACL) between the legacy .NET Framework system and the new .NET 9 microservices. It ensures that business semantics, transaction behavior, and external integrations remain consistent during the incremental migration.

## Core Abstractions
- **ICurrentUser / IUserContext**: Unified access to user identity and permissions, bridging legacy session logic to JWT claims.
- **IUnitOfWork / IDb2TransactionScope**: Preserves DB2 transaction semantics while allowing modern repository patterns.
- **IExternalAdapters**: Wraps calls to external systems (AMLO, NCB, Hisun) to allow for easier mock testing and future service extraction.
- **IReportGenerator**: Decouples business logic from specific reporting engines (Crystal, QuestPDF, FastReport).

## Principles
1. **Interface First**: Always depend on abstractions in BuildingBlocks.
2. **Preserve Semantics**: Ensure that rollbacks and audit trails behave identically to the legacy system.
3. **Async Support**: While legacy code was synchronous, all compatibility interfaces are async-first.
