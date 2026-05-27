using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Workflow.API.Models;

namespace Workflow.API.Features.Approvals;

public record GetApprovalQueueQuery(string UserId, string BranchId, string Role) : IRequest<IEnumerable<ApprovalTaskDto>>;

public class ApprovalQueryHandlers : IRequestHandler<GetApprovalQueueQuery, IEnumerable<ApprovalTaskDto>>
{
    public Task<IEnumerable<ApprovalTaskDto>> Handle(GetApprovalQueueQuery request, CancellationToken cancellationToken)
    {
        // Mock queue data based on assignment logic
        var mockTasks = new List<ApprovalTaskDto>
        {
            new ApprovalTaskDto(
                TaskId: Guid.NewGuid().ToString(),
                ApplicationId: "APP-20260519-1001",
                Level: 1,
                AssignedTo: string.Empty, // Unassigned, pooled by branch
                AssignedBranch: request.BranchId,
                CreatedAt: DateTime.UtcNow.AddHours(-2),
                SlaDeadline: DateTime.UtcNow.AddHours(46),
                ConcurrencyToken: Guid.NewGuid().ToString()
            )
        };

        return Task.FromResult<IEnumerable<ApprovalTaskDto>>(mockTasks);
    }
}
