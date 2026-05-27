# Permission Mapping Strategy

## Legacy vs. Modern Authorization

### Legacy Model
- Authorization relied on hardcoded `RoleCode`, `MenuPermission`, and `ButtonFlag` checks throughout the codebase.
- User context was bound to `Session["UserInfo"]`.

### Modern Model
- Authorization is decoupled into **Policies** evaluated against JWT Claims and centralized permission records.
- UI elements use generic permission guards rather than hardcoded logic.

## Mapping Matrix
| Legacy Artifact | Modern Abstraction | Scope | Example |
| :--- | :--- | :--- | :--- |
| `RoleCode` | Claim (`role`) | Global | `role: "LoanOfficer"` |
| `BranchCode` | Claim (`branch_id`) | Contextual | `branch_id: "BKK-01"` |
| `MenuPermission` | Policy (`screen:[name]:view`) | Screen | `Policy="screen:loan-origination:view"` |
| `ButtonFlag` | Policy (`action:[name]:[action]`) | Action | `Policy="action:loan:approve"` |

## Resolution Strategy
1. Identity Service maps legacy tables (`UserRoles`, `RolePermissions`) to flat string-based permissions during login.
2. Permissions are cached in Redis to minimize token payload size.
3. BuildingBlocks provides an `IPermissionContext` to evaluate these policies seamlessly.
