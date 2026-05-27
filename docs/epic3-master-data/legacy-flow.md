# Legacy Flow Analysis: Province Master

## Overview
The Province Master is a foundational reference data module used across the application (e.g., Branch setup, Customer addresses).

## Legacy Implementation
- **UI**: WebForms (`ProvinceList.aspx`, `ProvinceDetail.aspx`).
- **Grid**: DevExpress `ASPxGridView` with server-side paging/sorting via ViewState.
- **State**: Uses `Session["ActiveProvinceId"]` for temporary state during edit navigation.
- **Backend**: Direct ADO.NET calls via a `ProvinceBLL` and `ProvinceDAL` class.
- **DB Operations**: Synchronous SQL Server/DB2 queries depending on the legacy deployment split.

## Migration Challenges
- Removing ViewState dependence for grid sorting/pagination.
- Replacing the postback model with a stateless REST API.
- Mapping DevExpress filter expressions to modern generic OData or custom filter models.
