namespace Shared.Contracts.Workflow;

public enum WorkflowState
{
    Draft,
    Submitted,
    PendingNCB,
    UnderReview,
    PendingApproval,
    Approved,
    Rejected,
    Rework,
    Disbursed,
    Cancelled
}
