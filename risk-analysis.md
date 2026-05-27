# Risk Analysis & Mitigation Strategy

## 1. Business Logic Discrepancy
**Risk:** Re-writing the heavy `ILNormal` calculations (e.g., EIR, Judgment rules) in a new language (.NET 9) may introduce subtle bugs or floating-point discrepancies, breaking the strict requirement of 100% parity.
**Mitigation:** 
- Implement **Shadow Testing** or Parallel Runs. Run the legacy and modern calculations side-by-side using the same input and assert the outputs are identical before promoting the new system to production.
- Extensive Unit Testing on the domain models mapped directly from the old `BLL` C# files.

## 2. DevExpress to React UI Conversion
**Risk:** DevExpress `ASPxGridView` and `ASPxPivotGrid` have complex out-of-the-box behaviors (sorting, filtering, inline editing, callbacks). Recreating these flawlessly in React takes significant time.
**Mitigation:** 
- Utilize **TanStack Table** for advanced headless grid capabilities combined with custom shadcn/ui components.
- Map the legacy column and filter states thoroughly. Break complex grids down into simpler, paginated API calls.

## 3. AS400 DB2 Integration Constraints
**Risk:** The legacy system relies heavily on `IBM.Data.DB2.iSeries` and likely massive AS400 Stored Procedures which are hard to decipher or migrate.
**Mitigation:** 
- **Do not rewrite AS400 logic immediately.** The initial migration will connect to the same AS400 using modern .NET libraries (`IBM.Data.DB2.Core`).
- Map existing `DALAs400.cs` exactly to new Infrastructure repositories.

## 4. Crystal Reports Migration
**Risk:** `.rpt` files often contain hidden calculation formulas, distinct connection setups, and rigid layouts. Converting them to modern tools (QuestPDF / FastReport) can result in visual or data mismatches.
**Mitigation:** 
- Phase the report migration. Initially, keep the reports generation isolated (even keeping a small .NET Framework service alive just for reports if absolutely necessary, though FastReport .NET Core is preferred).
- Extract SQL queries from reports into the DB/API layer, leaving the report engine to act strictly as a dumb view template.

## 5. Token & SSO Complexity
**Risk:** `web.config` shows intricate integrations with external Auth menus and SSO tokens (`SSOTokenServiceAPIURL`, `BuildToken`). Getting authentication headers perfectly aligned in the microservice architecture might block frontend access.
**Mitigation:** 
- Dedicate an early sprint to map out the exact token lifecycle (Cookie -> Token -> API Gateway). Implement a mocked SSO for local development to prevent blocking the UI developers.