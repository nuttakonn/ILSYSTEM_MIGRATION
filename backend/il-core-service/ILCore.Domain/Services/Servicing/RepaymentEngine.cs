namespace ILCore.Domain.Services.Servicing;

public record LoanBalances(
    decimal OutstandingPrincipal,
    decimal UnpaidInterest,
    decimal LatePenalties,
    decimal CollectionFees,
    decimal LegalFees
);

public interface IRepaymentEngine
{
    IEnumerable<ILCore.Domain.Entities.Servicing.RepaymentAllocation> CalculateAllocations(decimal repaymentAmount, LoanBalances currentBalances);
}

public class RepaymentEngine : IRepaymentEngine
{
    public IEnumerable<ILCore.Domain.Entities.Servicing.RepaymentAllocation> CalculateAllocations(decimal repaymentAmount, LoanBalances currentBalances)
    {
        var remainingAmount = repaymentAmount;
        var allocations = new List<ILCore.Domain.Entities.Servicing.RepaymentAllocation>();

        decimal Allocate(ILCore.Domain.Entities.Servicing.AllocationType type, decimal balance)
        {
            if (balance <= 0 || remainingAmount <= 0) return 0;
            var amountToAllocate = Math.Min(balance, remainingAmount);
            allocations.Add(new ILCore.Domain.Entities.Servicing.RepaymentAllocation(type, amountToAllocate));
            remainingAmount -= amountToAllocate;
            return amountToAllocate;
        }

        // Priority Order
        Allocate(ILCore.Domain.Entities.Servicing.AllocationType.LegalFee, currentBalances.LegalFees);
        Allocate(ILCore.Domain.Entities.Servicing.AllocationType.LatePenalty, currentBalances.LatePenalties);
        Allocate(ILCore.Domain.Entities.Servicing.AllocationType.CollectionFee, currentBalances.CollectionFees);
        Allocate(ILCore.Domain.Entities.Servicing.AllocationType.Interest, currentBalances.UnpaidInterest);
        Allocate(ILCore.Domain.Entities.Servicing.AllocationType.Principal, currentBalances.OutstandingPrincipal);

        return allocations;
    }
}
