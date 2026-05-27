using System.Threading;
using System.Threading.Tasks;
using System.Data;
using MediatR;
using BuildingBlocks.Data;
using ILCore.Domain.Entities.Loans;

namespace ILCore.Application.Loans;

public interface ILoanRepository
{
    Task<LoanApplication?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<int> CreateDraftAsync(LoanApplication loan, IDbTransaction? transaction = null, CancellationToken ct = default);
    Task UpdateAsync(LoanApplication loan, IDbTransaction? transaction = null, CancellationToken ct = default);
    Task<string> GenerateApplicationNumberAsync(IDbTransaction? transaction = null, CancellationToken ct = default);
}

public record SaveLoanDraftCommand(SaveLoanDraftDto Data) : IRequest<int>;
public record SubmitLoanApplicationCommand(SubmitLoanApplicationDto Data) : IRequest;

public class LoanCommandHandlers : 
    IRequestHandler<SaveLoanDraftCommand, int>,
    IRequestHandler<SubmitLoanApplicationCommand>
{
    private readonly ILoanRepository _repository;
    private readonly IDb2TransactionScope _transactionScope;

    public LoanCommandHandlers(ILoanRepository repository, IDb2TransactionScope transactionScope)
    {
        _repository = repository;
        _transactionScope = transactionScope;
    }

    public async Task<int> Handle(SaveLoanDraftCommand request, CancellationToken cancellationToken)
    {
        try
        {
            if (request.Data.Id.HasValue && request.Data.Id > 0)
            {
                var existing = await _repository.GetByIdAsync(request.Data.Id.Value, cancellationToken);
                if (existing == null) throw new KeyNotFoundException("Draft not found.");
                
                // Logic to update draft fields...
                // existing.UpdateDraft(request.Data.ProductId, request.Data.RequestedAmount);
                await _repository.UpdateAsync(existing, _transactionScope.Transaction, cancellationToken);
                _transactionScope.Commit();
                return existing.Id;
            }
            else
            {
                var appNumber = await _repository.GenerateApplicationNumberAsync(_transactionScope.Transaction, cancellationToken);
                var draft = new LoanApplication(appNumber, request.Data.PrimaryCustomerId, request.Data.ProductId, request.Data.RequestedAmount);
                var id = await _repository.CreateDraftAsync(draft, _transactionScope.Transaction, cancellationToken);
                _transactionScope.Commit();
                return id;
            }
        }
        catch
        {
            _transactionScope.Rollback();
            throw;
        }
    }

    public async Task Handle(SubmitLoanApplicationCommand request, CancellationToken cancellationToken)
    {
        // 1. Idempotency Check (Mock logic - typically verify in cache or DB)
        
        var loan = await _repository.GetByIdAsync(request.Data.Id, cancellationToken);
        if (loan == null) throw new KeyNotFoundException("Loan application not found.");

        // 2. Business Validations
        if (loan.RequestedAmount <= 0) throw new ArgumentException("Requested amount must be greater than zero.");

        // 3. Workflow Transition
        loan.Submit();

        // 4. Transaction Commit
        try
        {
            await _repository.UpdateAsync(loan, _transactionScope.Transaction, cancellationToken);
            _transactionScope.Commit();
        }
        catch
        {
            _transactionScope.Rollback();
            throw;
        }
    }
}
