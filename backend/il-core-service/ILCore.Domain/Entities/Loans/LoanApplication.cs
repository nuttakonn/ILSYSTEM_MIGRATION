using Shared.Contracts.Workflow;

namespace ILCore.Domain.Entities.Loans;

public class LoanApplication
{
    public int Id { get; private set; }
    public string ApplicationNumber { get; private set; } = string.Empty;
    public int PrimaryCustomerId { get; private set; }
    public int ProductId { get; private set; }
    public decimal RequestedAmount { get; private set; }
    public WorkflowState Status { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private LoanApplication() { }

    public LoanApplication(string applicationNumber, int primaryCustomerId, int productId, decimal requestedAmount)
    {
        ApplicationNumber = applicationNumber;
        PrimaryCustomerId = primaryCustomerId;
        ProductId = productId;
        RequestedAmount = requestedAmount;
        Status = WorkflowState.Draft;
        CreatedAt = DateTime.UtcNow;
    }

    public void Submit()
    {
        if (Status != WorkflowState.Draft && Status != WorkflowState.Rework)
        {
            throw new InvalidOperationException($"Cannot submit application from state: {Status}");
        }
        Status = WorkflowState.Submitted;
    }
}
