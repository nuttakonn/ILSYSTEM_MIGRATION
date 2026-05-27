export interface LoanApplication {
  id: string;
  applicationNumber: string;
  primaryCustomerId: string;
  productId: string;
  requestedAmount: number;
  status: string;
}

export interface SaveLoanDraftDto {
  primaryCustomerId: string;
  productId: string;
  requestedAmount: number;
}

export interface SubmitLoanApplicationDto {
  applicationId: string;
}

export interface RuleResult {
  passed: boolean;
  ruleCode: string;
  message: string;
}

export interface DecisionSnapshot {
  applicationId: string;
  isEligible: boolean;
  totalScore: number;
  eligibilityResults: RuleResult[];
  scoreBreakdown: Record<string, number>;
  manualReviewTriggers: string[];
  evaluatedAt: string;
}
