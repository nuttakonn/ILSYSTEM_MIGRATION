namespace ILCore.Application.Financial;

public record DisburseLoanDto(
    int LoanId,
    string AccountNumber,
    string IdempotencyKey
);
