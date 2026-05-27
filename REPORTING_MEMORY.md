# REPORTING MEMORY — ILSystem Migration

## 1. Crystal Coexistence Strategy
*   **Sidecar API**: Complex legacy Crystal Reports that cannot be easily rewritten will be hosted in a .NET 4.8 sidecar microservice.
*   **Bridge Layer**: The `IReportGenerator` in `BuildingBlocks` will route requests to either the modern engine (QuestPDF/FastReport) or the legacy sidecar based on the report metadata.
*   **Decommissioning**: Reports will be migrated incrementally; once a modern equivalent is validated side-by-side, the legacy definition is marked as `Obsolete`.

## 2. Regulator Formatting Constraints
*   **BOT Compliance**: Reports destined for the Bank of Thailand must strictly adhere to the defined XML or Fixed-Width TXT schemas.
*   **No Styling**: Automated regulator exports must bypass standard layout engines to prevent inadvertent whitespace or encoding changes.

## 3. Thai Locale Formatting Rules
*   **Calendar**: Mandatory support for Buddhist Era (BE) dates in Thai-language reports (Year + 543).
*   **Font Rendering**: Modern engines must use fonts that correctly support Thai glyph positioning (e.g., TH Sarabun New) to avoid vowel/tone mark overlap.
*   **BahtText**: Financial reports must include a Thai Baht text conversion (e.g., "หนึ่งพันบาทถ้วน") for official loan contracts and receipts.

## 4. Decimal Precision Standards
*   **Currency**: Strictly 2 decimal places for all financial amounts (THB).
*   **Interest Rates**: Minimum 4 decimal places for internal calculations; 2-4 for display.
*   **Factors/Multipliers**: Minimum 6 decimal places to prevent cumulative rounding errors in large portfolios.

## 5. Rounding Semantics
*   **Standard**: Use `MidpointRounding.AwayFromZero` (Thai financial standard) unless the specific product stored procedure defines "Round Down" or "Half-to-Even".
*   **Consistency**: Rounding must occur at the final leg of calculation, not at intermediate steps, to match legacy Crystal formula outputs.

## 6. Export Compatibility Rules
*   **Excel**: Must preserve cell data types (Numeric vs. String). Formatting should be minimal to allow for user-driven pivot analysis.
*   **PDF**: Must be the "Source of Truth" for legal documents. Fonts must be embedded to ensure identical rendering across all client devices.

## 7. Financial Calculation Ownership
*   **Calculated Fields**: Heavy financial math (e.g., IRR, NPV, Total Interest) must be performed in the `Domain` service or a specialized `Reporting Read Model`, NOT inside the report template engine (QuestPDF/FastReport).
*   **Single Source of Truth**: The report template should only handle *presentation* logic.

## 8. Report Execution Architecture
*   **Read-Only Dapper**: Reports should use dedicated read-only connection strings and Dapper for performance.
*   **Parameter Sanitization**: All report parameters must be validated via MediatR queries before being passed to the data layer.

## 9. Async Reporting Constraints
*   **Timeout Handling**: Reports taking > 30 seconds must be moved to background processing.
*   **Notification**: Upon completion, the user is notified via the `Notification.API`, and the file is made available for download from the `IStorageService`.

## 10. BI Aggregation Boundaries
*   **Transactional vs. BI**: High-frequency aggregations for dashboards should use a specialized read model (populated via events or scheduled sync) to prevent DB2 table locking.

## 11. Read Model Strategy
*   **Flattened Tables**: Complex reports (e.g., Month-End Portfolio) should query flattened "Reporting Views" or materialized tables rather than joining 10+ normalized transactional tables.

## 12. Large Export Streaming Rules
*   **Memory Management**: Large CSV/Excel exports (> 50,000 rows) must be streamed using `System.IO.Pipelines` or sequential row reading to prevent `OutOfMemoryException` in the container.

## 13. Report Audit Requirements
*   **Log Fields**: Who generated the report, what parameters were used, execution duration, and file size.
*   **Compliance**: Sensitive reports (e.g., Customer Blacklist, Staff Permissions) must log a record even if the generation fails.

## 14. Excel Compatibility Constraints
*   **No Merged Cells**: Avoid merged cells in automated exports intended for user data analysis.
*   **Headers**: Column headers must be unique and valid for Excel Table conversion.

## 15. PDF Generation Standards
*   **PDF/A**: Use PDF/A-1b standard for long-term archiving of loan contracts.
*   **Watermarking**: Support for "COPY" or "VOID" watermarks based on application state.

## 16. Hidden Business Rules Discovered
*   **Zero-Balance Filtering**: Legacy reports often implicitly hide accounts with < 1 THB balance; the modern system must explicitly define these filters in the Query handlers.
*   **Branch Grouping**: "Virtual Branches" (Regional clusters) exist in reporting logic that are not present in the physical `Branches` table.

## 17. Report Validation Principles
*   **Total Sum Check**: The sum of detail rows must exactly match the report footer totals, checked at the code level before rendering.
*   **Date Range Locking**: Reports must prevent "future date" selection unless explicitly allowed for projection reports.

## 18. Side-by-Side Comparison Strategy
*   **Validation Tool**: During UAT, a "Pixel-Perfect" comparison tool will be used to highlight differences between legacy Crystal outputs and modern PDF generations.
*   **Tolerance**: 0% tolerance for financial totals; 5% tolerance for layout/spacing shifts.
