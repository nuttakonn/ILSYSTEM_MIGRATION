# Report Migration Strategy

## Crystal Reports Compatibility
- Legacy Crystal Reports will be hosted in a specialized "Legacy Report Service" (possibly a .NET 4.8 sidecar) if direct migration is too complex.
- New reports will use **QuestPDF** or **FastReport**.

## Contract
- Business modules request a report by name and parameters.
- The `IReportGenerator` handles the routing to the appropriate engine.
