using Shared.Contracts.Workflow;

namespace ILCore.Application.Loans;

public record LoanApplicationDto(
    int Id,
    string ApplicationNumber,
    int PrimaryCustomerId,
    int ProductId,
    decimal RequestedAmount,
    WorkflowState Status
);

public record SaveLoanDraftDto(
    int? Id,
    int PrimaryCustomerId,
    int ProductId,
    decimal RequestedAmount
);

public record SubmitLoanApplicationDto(
    int Id,
    string IdempotencyKey
);
