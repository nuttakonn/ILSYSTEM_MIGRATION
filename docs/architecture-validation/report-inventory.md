# Crystal Reports Inventory

## Overview
Analysis of the legacy source code (`find -name "*.rpt"`) revealed 23 Crystal Report files deeply embedded in the `ManageData/WorkProcess` directories.

## Identified Reports

### Campaign & Marketing
1. `rpCampaignProposals.rpt` - Campaign Proposals

### Operations & Pending
2. `rptPrint.rpt` (Report_ILPending)
3. `rptSum1.rpt` (Report_ILPending)
4. `rptPrint.rpt` (Report_Daily_Application_analysis)
5. `rpDaliyApplicationNew.rpt` (Report_DailyApplicationNew)
6. `rptPrint.rpt` (Report_SpeedTime_Using)

### Printing & Fulfillment
7. `rptPrint.rpt` (Report_PrintCustomer_AutoPay)
8. `rptDetail.rpt` (Report_Print_Sticker - EXCEL)
9. `rptPrint.rpt` (Report_Print_Sticker - PDF)
10. `rptPrint.rpt` (Report_Debit_Document)
11. `rptDetail.rpt` (Report_ILCase - EXCEL)
12. `rptDetail.rpt` (Report_ILCase - PDF)

### Judgment & Risk
13. `rptPrint.rpt` (Summary_reject)
14. `rptPrint.rpt` (Report_Change_OccupationType)

### FOB / Process Sub-reports
15. `subReportReject.rpt`
16. `ReportPromotion.rpt`
17. `subReportApprove.rpt`
18. `ReportApproveInstallment.rpt`
19. `BlankReport.rpt`
20. `subReportCancel.rpt`
21. `ReportPromotion.rpt` (PDF_Promotion)

## Analysis & Risks
- **Subreports**: The FOB process clearly utilizes composite reports (`subReportReject`, `subReportApprove`). These are notoriously difficult to migrate directly to pure SQL/HTML and require robust reporting engines.
- **Multiple Formats**: Legacy distinguishes between EXCEL and PDF variants of the same report (e.g., `Report_ILCase`).

## Migration Recommendation
Given the complexity (subreports, diverse export formats) and the constraints of preserving 100% business logic:
- **Phase 1**: Keep report generation isolated. Given the target is .NET 9, evaluate **FastReport .NET** or **QuestPDF**. QuestPDF is excellent for code-first PDF generation but struggles with Excel exports. FastReport may offer a closer visual designer analog to Crystal Reports.
- **Action**: Extract the SQL logic binding these `.rpt` files into the `Reporting Service` immediately, ensuring data parity before tackling UI layout.