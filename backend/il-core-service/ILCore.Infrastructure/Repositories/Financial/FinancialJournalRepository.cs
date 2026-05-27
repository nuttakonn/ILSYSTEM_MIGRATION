using System.Threading;
using System.Threading.Tasks;
using System.Data;
using ILCore.Application.Financial;
using ILCore.Domain.Entities.Financial;

namespace ILCore.Infrastructure.Repositories.Financial;

public class FinancialJournalRepository : IFinancialJournalRepository
{
    public Task<FinancialJournal?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken ct = default)
    {
        // Mock Implementation
        return Task.FromResult<FinancialJournal?>(null);
    }

    public Task SaveAsync(FinancialJournal journal, IDbTransaction? transaction = null, CancellationToken ct = default)
    {
        // Mock Implementation
        return Task.CompletedTask;
    }
}
