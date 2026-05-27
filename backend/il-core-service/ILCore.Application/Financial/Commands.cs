using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BuildingBlocks.Data;
using BuildingBlocks.Integrations;
using ILCore.Application.Loans;
using ILCore.Domain.Entities.Financial;
using Shared.Contracts.Workflow;

namespace ILCore.Application.Financial;

public interface IFinancialJournalRepository
{
    Task<FinancialJournal?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken ct = default);
    Task SaveAsync(FinancialJournal journal, System.Data.IDbTransaction? transaction = null, CancellationToken ct = default);
}

public record DisburseLoanCommand(DisburseLoanDto Data) : IRequest<JournalStatus>;

public class FinancialCommandHandlers : IRequestHandler<DisburseLoanCommand, JournalStatus>
{
    private readonly ILoanRepository _loanRepository;
    private readonly IFinancialJournalRepository _journalRepository;
    private readonly IDb2TransactionScope _transactionScope;
    private readonly IHisunService _hisunService;

    public FinancialCommandHandlers(
        ILoanRepository loanRepository,
        IFinancialJournalRepository journalRepository,
        IDb2TransactionScope transactionScope,
        IHisunService hisunService)
    {
        _loanRepository = loanRepository;
        _journalRepository = journalRepository;
        _transactionScope = transactionScope;
        _hisunService = hisunService;
    }

    public async Task<JournalStatus> Handle(DisburseLoanCommand request, CancellationToken cancellationToken)
    {
        // 1. Idempotency Check
        var existingJournal = await _journalRepository.GetByIdempotencyKeyAsync(request.Data.IdempotencyKey, cancellationToken);
        if (existingJournal != null)
        {
            return existingJournal.Status; // Return cached result
        }

        // 2. Validate Loan State
        var loan = await _loanRepository.GetByIdAsync(request.Data.LoanId, cancellationToken);
        if (loan == null) throw new KeyNotFoundException("Loan not found");
        
        // Assume Approved is the required state (in real system, we'd use the workflow engine resolver)
        if (loan.Status != WorkflowState.Approved)
            throw new InvalidOperationException($"Cannot disburse loan in {loan.Status} state.");

        // 3. Create Intent (Pending Journal)
        var transactionId = $"TXN-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8)}";
        var journal = new FinancialJournal(transactionId, loan.Id, loan.RequestedAmount, DateTime.UtcNow.Date, request.Data.IdempotencyKey);

        try
        {
            await _journalRepository.SaveAsync(journal, _transactionScope.Transaction, cancellationToken);
            _transactionScope.Commit(); // Commit the INTENT to DB2
        }
        catch
        {
            _transactionScope.Rollback();
            throw;
        }

        // 4. Call External Banking Integration
        try
        {
            var hisunRequest = new HisunDisbursementRequest(transactionId, request.Data.AccountNumber, loan.RequestedAmount);
            var response = await _hisunService.DisburseFundsAsync(hisunRequest, cancellationToken);

            if (response.Success)
            {
                journal.MarkSuccess();
                // We'd also update the Loan status to Disbursed here using a new transaction scope
            }
            else
            {
                journal.MarkFailed(response.ErrorCode ?? "Unknown Error");
            }
        }
        catch (TimeoutException ex)
        {
            // Crucial: We do NOT rollback the DB2 intent. We mark it Unknown for reconciliation.
            journal.MarkUnknown("Hisun Gateway Timeout: " + ex.Message);
        }
        catch (Exception ex)
        {
            journal.MarkFailed(ex.Message);
        }

        // 5. Save Final Status (Requires a new scope or direct connection since previous was committed)
        // In a full implementation, we'd inject a factory or open a new connection for the status update.
        // For Epic 5.4 demonstration, we'll assume SaveAsync handles it without the transaction parameter.
        await _journalRepository.SaveAsync(journal, null, cancellationToken);

        return journal.Status;
    }
}
