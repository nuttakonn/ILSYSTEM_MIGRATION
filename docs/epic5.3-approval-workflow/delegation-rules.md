# Delegation Rules

## Principles
- Users can delegate their approval authority to a peer or superior (never a subordinate) for a specified date range.
- **Tracking**: The `ApproverId` is recorded as the active user, but an `OnBehalfOf` field captures the delegator's ID.

## Implementation
- `IDelegationResolver` checks the Identity cache for active delegations during assignment and queue fetching.
