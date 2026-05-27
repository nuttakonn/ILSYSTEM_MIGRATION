using ILCore.Domain.Services.Validation;
using ILCore.Domain.Entities.Loans;

namespace ILCore.Domain.Services.Validation.Rules;

public class LoanEvaluationContext
{
    public LoanApplication Loan { get; }
    public int CustomerAge { get; }
    public decimal MonthlyIncome { get; }
    public decimal MonthlyDebt { get; }
    public bool HasAmloClearance { get; }

    public LoanEvaluationContext(LoanApplication loan, int customerAge, decimal monthlyIncome, decimal monthlyDebt, bool hasAmloClearance)
    {
        Loan = loan;
        CustomerAge = customerAge;
        MonthlyIncome = monthlyIncome;
        MonthlyDebt = monthlyDebt;
        HasAmloClearance = hasAmloClearance;
    }

    public decimal DebtServiceRatio => MonthlyIncome > 0 ? (MonthlyDebt / MonthlyIncome) * 100 : 100;
}

public class AgeEligibilityRule : IEligibilityRule<LoanEvaluationContext>
{
    public string RuleCode => "ELIG_AGE_01";

    public Task<RuleResult> EvaluateAsync(LoanEvaluationContext context, CancellationToken ct = default)
    {
        bool passed = context.CustomerAge >= 20 && context.CustomerAge <= 65;
        string msg = passed ? "Age within acceptable range." : $"Age {context.CustomerAge} is outside the allowed range of 20-65.";
        return Task.FromResult(new RuleResult(passed, RuleCode, msg));
    }
}

public class DsrEligibilityRule : IEligibilityRule<LoanEvaluationContext>
{
    public string RuleCode => "ELIG_DSR_01";

    public Task<RuleResult> EvaluateAsync(LoanEvaluationContext context, CancellationToken ct = default)
    {
        bool passed = context.DebtServiceRatio <= 70;
        string msg = passed ? "DSR is acceptable." : $"DSR {context.DebtServiceRatio:F2}% exceeds the maximum limit of 70%.";
        return Task.FromResult(new RuleResult(passed, RuleCode, msg));
    }
}
