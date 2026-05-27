# Manual Review Rules

## Triggers for Manual Underwriting
Even if a loan passes automated eligibility, it may be flagged for manual review:
- **DSR Margin**: DSR is between 65% and 70%.
- **Borderline Score**: Credit score is within 10 points of the cutoff threshold.
- **High Risk Occupation**: E.g., Freelance, Unregistered Business.
- **Missing NCB Data**: 'Thin file' customers with no credit history.

## Workflow Impact
- Flagging a manual review changes the target workflow state from `Approved` (auto-approve) to `PendingApproval` (L1/L2).
- The `DecisionSnapshot` must clearly list the manual review triggers.
