# Legacy Auth & Permission Mapping

## Identity Bridge
- **Legacy**: `Session[\"UserId\"]`, `Session[\"BranchId\"]`.
- **Modern**: JWT Claims (`sub`, `branch_id`).

## Permission Mapping
| Legacy Permission | Modern Claim / Role | Scope |
|-------------------|-------------------|-------|
| `PERM_LOAN_APPROVE` | `loan:approve` | Action |
| `PERM_REPORT_VIEW` | `report:view` | Action |
| `ADMIN` | `role:admin` | Global |

## Session-to-Token Strategy
- The Gateway API will handle initial authentication.
- For services still requiring legacy session data, a "Session Bridge" service may be implemented to query the legacy session store (if Redis-backed) or an equivalent compatibility database.
