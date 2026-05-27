namespace ILCore.Domain.Entities.Financial;

public enum JournalStatus
{
    Pending,
    Success,
    Failed,
    Unknown
}

public class FinancialJournal
{
    public string TransactionId { get; private set; }
    public int LoanId { get; private set; }
    public decimal Amount { get; private set; }
    public JournalStatus Status { get; private set; }
    public DateTime BusinessDate { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public string IdempotencyKey { get; private set; }
    public string? ErrorMessage { get; private set; }

    private FinancialJournal() { TransactionId = string.Empty; IdempotencyKey = string.Empty; }

    public FinancialJournal(string transactionId, int loanId, decimal amount, DateTime businessDate, string idempotencyKey)
    {
        TransactionId = transactionId;
        LoanId = loanId;
        Amount = amount;
        BusinessDate = businessDate;
        IdempotencyKey = idempotencyKey;
        Status = JournalStatus.Pending;
        CreatedAt = DateTime.UtcNow;
    }

    public void MarkSuccess()
    {
        if (Status != JournalStatus.Pending && Status != JournalStatus.Unknown)
            throw new InvalidOperationException("Invalid state transition for journal.");
        Status = JournalStatus.Success;
    }

    public void MarkFailed(string error)
    {
        if (Status != JournalStatus.Pending && Status != JournalStatus.Unknown)
            throw new InvalidOperationException("Invalid state transition for journal.");
        Status = JournalStatus.Failed;
        ErrorMessage = error;
    }

    public void MarkUnknown(string reason)
    {
        if (Status != JournalStatus.Pending)
            throw new InvalidOperationException("Invalid state transition for journal.");
        Status = JournalStatus.Unknown;
        ErrorMessage = reason;
    }
}
