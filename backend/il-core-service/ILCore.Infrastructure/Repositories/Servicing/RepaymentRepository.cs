using System.Threading;
using System.Threading.Tasks;
using System.Data;
using ILCore.Application.Servicing;
using ILCore.Domain.Entities.Servicing;
using ILCore.Domain.Services.Servicing;

namespace ILCore.Infrastructure.Repositories.Servicing;

public class RepaymentRepository : IRepaymentRepository
{
    public Task<RepaymentTransaction?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken ct = default)
    {
        // Mock Implementation
        return Task.FromResult<RepaymentTransaction?>(null);
    }

    public Task SaveAsync(RepaymentTransaction transaction, IDbTransaction? dbTransaction = null, CancellationToken ct = default)
    {
        // Mock Implementation: Insert into RepaymentTransactions and RepaymentAllocations tables
        return Task.CompletedTask;
    }

    public Task<LoanBalances> GetLoanBalancesAsync(int loanId, CancellationToken ct = default)
    {
        // Mock Implementation: Fetch from LOAN_BALANCE
        return Task.FromResult(new LoanBalances(100000m, 500m, 100m, 0m, 0m));
    }
}
