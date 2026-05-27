namespace ILCore.Application.Servicing;

public record ProcessRepaymentDto(
    int LoanId,
    decimal Amount,
    string IdempotencyKey
);

public record RepaymentAllocationDto(
    string Type,
    decimal Amount
);

public record RepaymentResultDto(
    string TransactionId,
    decimal TotalAmount,
    IEnumerable<RepaymentAllocationDto> Allocations
);
