using System.Threading;
using System.Threading.Tasks;
using MediatR;

namespace ILCore.Application.Loans;

public record GetLoanByIdQuery(int Id) : IRequest<LoanApplicationDto?>;

public class LoanQueryHandlers : IRequestHandler<GetLoanByIdQuery, LoanApplicationDto?>
{
    private readonly ILoanRepository _repository;

    public LoanQueryHandlers(ILoanRepository repository)
    {
        _repository = repository;
    }

    public async Task<LoanApplicationDto?> Handle(GetLoanByIdQuery request, CancellationToken cancellationToken)
    {
        var loan = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (loan == null) return null;

        return new LoanApplicationDto(
            loan.Id,
            loan.ApplicationNumber,
            loan.PrimaryCustomerId,
            loan.ProductId,
            loan.RequestedAmount,
            loan.Status
        );
    }
}
