# ADR 011: Crystal Coexistence Strategy

## Status
Accepted

## Context
The legacy system has hundreds of complex Crystal Reports. Rewriting all of them to a modern engine (QuestPDF) in a single phase is high-risk and time-consuming.

## Decision
We will use a **Crystal Coexistence Strategy**. A .NET 4.8 "Sidecar API" will host the legacy Crystal Reports runtime. The modern .NET 10 system will proxy requests to this sidecar during the transition period.

## Alternatives Considered
*   **Big Bang Rewrite**: Extremely high risk, delays migration completion.
*   **Drop Reporting support**: Not an option for a banking system.

## Consequences
*   **Positive**: Immediate availability of all reports, reduced migration risk, incremental modernization path.
*   **Negative**: Requires maintaining a legacy .NET 4.8 environment/container.

## Tradeoffs
Trading architectural purity for business continuity and risk mitigation.

## Migration Impact
Minimal for users; they continue to see legacy reports until they are progressively replaced.

## Operational Impact
Requires managing two reporting runtimes side-by-side.

## Rollback Considerations
The sidecar is the fallback; as reports are migrated, the dependency on the sidecar decreases.
