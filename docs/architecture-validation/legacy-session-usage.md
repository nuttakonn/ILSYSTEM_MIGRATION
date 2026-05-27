# Legacy Session & ViewState Usage

## Overview
WebForms relies heavily on server-side `Session` and page-level `ViewState`. Migrating to a stateless React + .NET 9 API architecture requires a total redesign of this state management.

## Search Findings

### 1. Session Usage
- **Auth / User Context**: `Session["UserInfo"]`, `Session["TestAuth"]`. Used extensively in `Home.aspx` and across base pages to hold permissions and user details.
- **Data Caching**: `Session["ds_Note"]` holds a full `DataSet` of Notes.
- **Risk**: .NET 9 APIs are stateless. 
- **Migration Strategy**: 
  - `UserInfo` must be encoded into the JWT Token payload (Claims) or cached in **Redis** keyed by the user's connection token.
  - `ds_Note` (DataSets) must be replaced with stateless API calls returning JSON arrays, utilizing frontend caching (TanStack Query) instead of server memory.

### 2. ViewState Usage
- **Grid State Management**: Heavy usage in `RankOfVendor.aspx` (`ViewState["ClonedTable"]`, `ViewState["OrigData"]`, `ViewState["MovedData"]`). 
- **List States**: `DeleteCampaign.aspx` uses `ViewState["ds_gvListCampaign"]`.
- **Risk**: WebForms uses ViewState to persist grid edits across postbacks. DevExpress relies heavily on this.
- **Migration Strategy**: 
  - The React frontend (via `Zustand` or local component `useState`) must assume responsibility for uncommitted grid edits.
  - "Save" operations will submit the entire delta payload to the .NET 9 API, eliminating the need for `OrigData` vs `MovedData` comparisons on the backend.

## Architectural Enforcement
The target .NET 9 APIs must be strictly **Stateless**. No in-memory cache or sessions (ISession) should be used for business workflow states. Redis will only be used for Distributed Caching (Lookup tables) and IAM Token revocations.