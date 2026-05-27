namespace ILCore.Domain.Services.Validation;

public record RuleResult(bool Passed, string RuleCode, string Message, string? Detail = null);

public interface IEligibilityRule<in TContext>
{
    string RuleCode { get; }
    Task<RuleResult> EvaluateAsync(TContext context, CancellationToken ct = default);
}

public interface IScoringRule<in TContext>
{
    string RuleCode { get; }
    Task<int> CalculateScoreAsync(TContext context, CancellationToken ct = default);
}

public record DecisionSnapshot(
    string ApplicationId,
    bool IsEligible,
    int TotalScore,
    IEnumerable<RuleResult> EligibilityResults,
    Dictionary<string, int> ScoreBreakdown,
    IEnumerable<string> ManualReviewTriggers,
    DateTime EvaluatedAt
);

public interface IValidationEngine
{
    Task<DecisionSnapshot> EvaluateApplicationAsync(string applicationId, CancellationToken ct = default);
}
