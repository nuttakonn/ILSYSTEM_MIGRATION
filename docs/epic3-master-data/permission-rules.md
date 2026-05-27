# Permission Rules: Province Master

## Policies
- **View**: `Policy="action:masterdata:view"`
- **Edit/Create/Delete**: `Policy="action:masterdata:manage"`

## Legacy Mapping
- Legacy `PERM_MASTER_VIEW` maps to `action:masterdata:view`.
- Legacy `PERM_MASTER_EDIT` maps to `action:masterdata:manage`.

## Enforcement
- APIs are protected via standard `[Authorize(Policy = "...")]` attributes.
- Frontend hides edit/delete buttons if the user lacks the `manage` permission.
