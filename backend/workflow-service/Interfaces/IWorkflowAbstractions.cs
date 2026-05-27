using Shared.Contracts.Workflow;
using Workflow.API.Models;

namespace Workflow.API.Interfaces;

public interface IWorkflowStateResolver
{
    Task<WorkflowState> GetCurrentStateAsync(string applicationId);
}

public interface ITransitionValidator
{
    Task<bool> CanTransitionAsync(string applicationId, WorkflowState from, WorkflowState to);
}

public interface IApprovalPolicyResolver
{
    Task<IEnumerable<string>> GetRequiredRolesForApprovalAsync(string applicationId, decimal amount);
}

public interface IApprovalEngine
{
    Task<WorkflowState> ProcessDecisionAsync(ApprovalDecision decision);
}
