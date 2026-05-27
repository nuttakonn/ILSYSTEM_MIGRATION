# ADR 009: Async Reporting Strategy

## Status
Accepted

## Context
Legacy Crystal Reports often executed synchronously, causing browser timeouts and blocking the UI thread for large datasets.

## Decision
We will adopt an **Async Reporting Strategy**. Reports that exceed a 5-second threshold are executed in the background. Users are notified via a notification service when the file is ready for download.

## Alternatives Considered
*   **Synchronous Execution with longer timeouts**: Leads to poor user experience and server resource locking.

## Consequences
*   **Positive**: Stable UI, better resource management, ability to generate very large exports without impact.
*   **Negative**: Requires status tracking UI, background worker infrastructure.

## Tradeoffs
Trading "instant" report viewing for system stability and reliable generation.

## Migration Impact
Requires UI changes to provide a "Report History/Download" area.

## Operational Impact
Requires `IStorageService` (e.g., S3/Blob) to store generated files temporarily.

## Rollback Considerations
Simple reports can remain synchronous; the pattern is easily extensible.
