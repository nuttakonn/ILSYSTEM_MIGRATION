using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ILCore.Domain.Services.Validation;
using ILCore.Domain.Services.Validation.Rules;
using ILCore.Domain.Entities.Loans;
using BuildingBlocks.Integrations;
using ILCore.Application.Loans;

namespace ILCore.Infrastructure.Services.Validation;

public class LoanValidationEngine : IValidationEngine
{
    private readonly IEnumerable<IEligibilityRule<LoanEvaluationContext>> _eligibilityRules;
    private readonly IAmloService _amloService;
    private readonly ILoanRepository _loanRepository;

    public LoanValidationEngine(
        IEnumerable<IEligibilityRule<LoanEvaluationContext>> eligibilityRules,
        IAmloService amloService,
        ILoanRepository loanRepository)
    {
        _eligibilityRules = eligibilityRules;
        _amloService = amloService;
        _loanRepository = loanRepository;
    }

    public async Task<DecisionSnapshot> EvaluateApplicationAsync(string applicationId, CancellationToken ct = default)
    {
        if (!int.TryParse(applicationId, out int loanId))
        {
            throw new ArgumentException("Invalid Application ID format.", nameof(applicationId));
        }

        var loan = await _loanRepository.GetByIdAsync(loanId, ct);
        if (loan == null) throw new KeyNotFoundException("Loan not found.");

        // 1. External Integrations
        var amloResult = await _amloService.CheckPersonAsync(loan.PrimaryCustomerId.ToString(), ct);

        // 2. Build Context (Mocking external data like income/debt for now)
        var context = new LoanEvaluationContext(
            loan: loan,
            customerAge: 35, // Mock age
            monthlyIncome: 50000, // Mock income
            monthlyDebt: 15000, // Mock debt
            hasAmloClearance: !amloResult.IsBlacklisted
        );

        // 3. Evaluate Eligibility Rules
        var results = new List<RuleResult>();
        foreach (var rule in _eligibilityRules)
        {
            results.Add(await rule.EvaluateAsync(context, ct));
        }

        // Add AMLO as an implicit rule result
        results.Add(new RuleResult(!amloResult.IsBlacklisted, "ELIG_AMLO_01", amloResult.IsBlacklisted ? "Blacklisted by AMLO" : "AMLO Clear"));

        bool isEligible = results.All(r => r.Passed);

        // 4. Manual Review Triggers
        var manualReviewTriggers = new List<string>();
        if (isEligible && context.DebtServiceRatio > 65)
        {
            manualReviewTriggers.Add("DSR_MARGINAL");
        }

        // 5. Mock Score Breakdown
        var scoreBreakdown = new Dictionary<string, int>
        {
            { "Age", 15 },
            { "Income", 25 }
        };

        return new DecisionSnapshot(
            ApplicationId: applicationId,
            IsEligible: isEligible,
            TotalScore: scoreBreakdown.Values.Sum(),
            EligibilityResults: results,
            ScoreBreakdown: scoreBreakdown,
            ManualReviewTriggers: manualReviewTriggers,
            EvaluatedAt: DateTime.UtcNow
        );
    }
}
