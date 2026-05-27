using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BuildingBlocks.Data;
using ILCore.Domain.Entities.Servicing;
using ILCore.Domain.Services.Servicing;

namespace ILCore.Application.Servicing;

public interface IRepaymentRepository
{
    Task<RepaymentTransaction?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken ct = default);
    Task SaveAsync(RepaymentTransaction transaction, System.Data.IDbTransaction? dbTransaction = null, CancellationToken ct = default);
    Task<LoanBalances> GetLoanBalancesAsync(int loanId, CancellationToken ct = default);
}

public record ProcessRepaymentCommand(ProcessRepaymentDto Data) : IRequest<RepaymentResultDto>;

public class ServicingCommandHandlers : IRequestHandler<ProcessRepaymentCommand, RepaymentResultDto>
{
    private readonly IRepaymentRepository _repaymentRepository;
    private readonly IRepaymentEngine _repaymentEngine;
    private readonly IDb2TransactionScope _transactionScope;

    public ServicingCommandHandlers(
        IRepaymentRepository repaymentRepository,
        IRepaymentEngine repaymentEngine,
        IDb2TransactionScope transactionScope)
    {
        _repaymentRepository = repaymentRepository;
        _repaymentEngine = repaymentEngine;
        _transactionScope = transactionScope;
    }

    public async Task<RepaymentResultDto> Handle(ProcessRepaymentCommand request, CancellationToken cancellationToken)
    {
        // 1. Idempotency Check
        var existing = await _repaymentRepository.GetByIdempotencyKeyAsync(request.Data.IdempotencyKey, cancellationToken);
        if (existing != null)
        {
            return MapToDto(existing);
        }

        // 2. Fetch Balances
        var balances = await _repaymentRepository.GetLoanBalancesAsync(request.Data.LoanId, cancellationToken);

        // 3. Calculate Allocations
        var allocations = _repaymentEngine.CalculateAllocations(request.Data.Amount, balances);

        // 4. Create Transaction
        var transactionId = $"REP-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8)}";
        var transaction = new RepaymentTransaction(transactionId, request.Data.LoanId, request.Data.Amount, request.Data.IdempotencyKey);
        
        foreach (var allocation in allocations)
        {
            transaction.AddAllocation(allocation.Type, allocation.Amount);
        }

        // 5. Save & Commit
        try
        {
            await _repaymentRepository.SaveAsync(transaction, _transactionScope.Transaction, cancellationToken);
            // Additionally: Update LOAN_BALANCE tables based on allocations here.
            _transactionScope.Commit();
        }
        catch
        {
            _transactionScope.Rollback();
            throw;
        }

        return MapToDto(transaction);
    }

    private static RepaymentResultDto MapToDto(RepaymentTransaction tx)
    {
        return new RepaymentResultDto(
            tx.TransactionId,
            tx.TotalAmount,
            tx.Allocations.Select(a => new RepaymentAllocationDto(a.Type.ToString(), a.Amount))
        );
    }
}
