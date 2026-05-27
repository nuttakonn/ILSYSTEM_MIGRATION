import type { DecisionSnapshot } from '../../types';
import { CheckCircle, XCircle, AlertTriangle } from 'lucide-react';

interface ValidationResultProps {
  decision: DecisionSnapshot;
}

export const ValidationResult = ({ decision }: ValidationResultProps) => {
  return (
    <div className="space-y-6 p-4 border rounded-lg bg-card text-card-foreground shadow-sm">
      {/* Status Banner */}
      <div className={`p-4 rounded-md flex items-center gap-3 ${decision.isEligible ? 'bg-green-50 text-green-800 border border-green-200' : 'bg-red-50 text-red-800 border border-red-200'}`}>
        {decision.isEligible ? <CheckCircle className="w-6 h-6" /> : <XCircle className="w-6 h-6" />}
        <span className="text-lg font-semibold">
          {decision.isEligible ? 'Application Eligible' : 'Application Not Eligible'}
        </span>
      </div>

      {/* Total Score */}
      <div className="flex justify-between items-center border-b pb-4">
        <span className="text-muted-foreground font-medium">Total Credit Score</span>
        <span className="text-2xl font-bold">{decision.totalScore}</span>
      </div>

      {/* Rule Results */}
      <div>
        <h3 className="font-semibold mb-3">Eligibility Rules</h3>
        <div className="space-y-2">
          {decision.eligibilityResults.map((result) => (
            <div key={result.ruleCode} className="flex items-start gap-2 p-2 rounded-md bg-muted/40">
              {result.passed ? (
                <CheckCircle className="w-5 h-5 text-green-600 mt-0.5 flex-shrink-0" />
              ) : (
                <XCircle className="w-5 h-5 text-red-600 mt-0.5 flex-shrink-0" />
              )}
              <div>
                <div className="font-medium text-sm">{result.ruleCode}</div>
                <div className="text-xs text-muted-foreground">{result.message}</div>
              </div>
            </div>
          ))}
        </div>
      </div>

      {/* Manual Review Triggers */}
      {decision.manualReviewTriggers.length > 0 && (
        <div className="p-4 bg-amber-50 border border-amber-200 rounded-md">
          <div className="flex items-center gap-2 text-amber-800 mb-2">
            <AlertTriangle className="w-5 h-5 flex-shrink-0" />
            <h3 className="font-semibold">Manual Review Triggers</h3>
          </div>
          <ul className="list-disc list-inside text-sm text-amber-700 space-y-1">
            {decision.manualReviewTriggers.map((trigger, index) => (
              <li key={index}>{trigger}</li>
            ))}
          </ul>
        </div>
      )}

      <div className="text-[10px] text-muted-foreground pt-4 border-t uppercase tracking-wider">
        Evaluated at: {new Date(decision.evaluatedAt).toLocaleString()}
      </div>
    </div>
  );
};
