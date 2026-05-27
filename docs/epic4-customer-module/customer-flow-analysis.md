# Customer Flow Analysis

## Legacy Implementation Overview
- **UI**: WebForms (`CustomerSearch.aspx`, `CustomerProfile.aspx`).
- **State Management**: Heavy reliance on `Session["CustomerID"]` to maintain context across multiple tabs (Personal Info, Address, Occupation, Relations). ViewState used for DevExpress grids.
- **Side Effects**: Address changes trigger cascading updates to related active loan contact info. Integration calls (AMLO, NCB) are triggered synchronously on save.
- **Exports**: DevExpress `ASPxGridViewExporter` used for customer list exports.

## Modernization Strategy
- **Routing**: Replace Session state with explicit URL routing (e.g., `/customers/:id/profile`, `/customers/:id/address`).
- **State**: Use TanStack Query for server state caching and Zustand for local form step state if needed.
- **Grids**: Replace DevExpress with TanStack Table, utilizing server-side pagination/filtering via Minimal APIs.
- **Integrations**: Shift external calls to background jobs or async adapters using `IExternalAdapters` to prevent UI freezing.
