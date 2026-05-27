namespace ILCore.Domain.Entities.Servicing;

public enum AllocationType
{
    LegalFee,
    LatePenalty,
    CollectionFee,
    Interest,
    Principal
}

public class RepaymentAllocation
{
    public int Id { get; private set; }
    public int RepaymentTransactionId { get; private set; }
    public AllocationType Type { get; private set; }
    public decimal Amount { get; private set; }

    private RepaymentAllocation() { }

    public RepaymentAllocation(AllocationType type, decimal amount)
    {
        Type = type;
        Amount = amount;
    }
}

public class RepaymentTransaction
{
    public string TransactionId { get; private set; }
    public int LoanId { get; private set; }
    public decimal TotalAmount { get; private set; }
    public DateTime ProcessedAt { get; private set; }
    public string IdempotencyKey { get; private set; }
    
    private readonly List<RepaymentAllocation> _allocations = new();
    public IReadOnlyCollection<RepaymentAllocation> Allocations => _allocations.AsReadOnly();

    private RepaymentTransaction() { TransactionId = string.Empty; IdempotencyKey = string.Empty; }

    public RepaymentTransaction(string transactionId, int loanId, decimal totalAmount, string idempotencyKey)
    {
        TransactionId = transactionId;
        LoanId = loanId;
        TotalAmount = totalAmount;
        IdempotencyKey = idempotencyKey;
        ProcessedAt = DateTime.UtcNow;
    }

    public void AddAllocation(AllocationType type, decimal amount)
    {
        if (amount <= 0) return;
        _allocations.Add(new RepaymentAllocation(type, amount));
    }
}
