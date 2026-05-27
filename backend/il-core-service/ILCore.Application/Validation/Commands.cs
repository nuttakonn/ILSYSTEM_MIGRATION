using System.Threading;
using System.Threading.Tasks;
using MediatR;
using ILCore.Domain.Services.Validation;

namespace ILCore.Application.Validation;

public record EvaluateLoanCommand(int LoanId) : IRequest<DecisionSnapshot>;

public class ValidationCommandHandlers : IRequestHandler<EvaluateLoanCommand, DecisionSnapshot>
{
    private readonly IValidationEngine _validationEngine;

    public ValidationCommandHandlers(IValidationEngine validationEngine)
    {
        _validationEngine = validationEngine;
    }

    public async Task<DecisionSnapshot> Handle(EvaluateLoanCommand request, CancellationToken cancellationToken)
    {
        // The engine orchestrates the rules and external adapters.
        // It returns a serializable snapshot of the decision.
        var snapshot = await _validationEngine.EvaluateApplicationAsync(request.LoanId.ToString(), cancellationToken);
        
        // Optionally, persist snapshot to database via a repository here
        // await _snapshotRepository.SaveAsync(snapshot, cancellationToken);
        
        return snapshot;
    }
}
