using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Workflow.API.Models;

namespace Workflow.API.Features.Approvals;

public record ProcessApprovalCommand(ProcessApprovalDto Data, string UserId) : IRequest<bool>;

public class ApprovalCommandHandlers : IRequestHandler<ProcessApprovalCommand, bool>
{
    private readonly Interfaces.IApprovalEngine _approvalEngine;

    public ApprovalCommandHandlers(Interfaces.IApprovalEngine approvalEngine)
    {
        _approvalEngine = approvalEngine;
    }

    public async Task<bool> Handle(ProcessApprovalCommand request, CancellationToken cancellationToken)
    {
        var decision = new ApprovalDecision(
            ApplicationId: request.Data.ApplicationId,
            ApproverId: request.UserId,
            Approved: request.Data.IsApproved,
            Notes: request.Data.Notes
        );

        // In a real system, we'd check the concurrency token and handle rework logic.
        // If it's a rework, we transition to Rework state instead of Approve/Reject.
        var newState = await _approvalEngine.ProcessDecisionAsync(decision);
        
        return newState == Shared.Contracts.Workflow.WorkflowState.Approved;
    }
}
