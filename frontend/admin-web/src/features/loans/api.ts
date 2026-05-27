import { apiClient } from '../../lib/api-client';
import type { LoanApplication, SaveLoanDraftDto, SubmitLoanApplicationDto, DecisionSnapshot } from './types';

export const saveLoanDraft = async (data: SaveLoanDraftDto): Promise<LoanApplication> => {
  const response = await apiClient.post<LoanApplication>('/api/v1/loans/draft', data);
  return response.data;
};

export const submitLoanApplication = async (data: SubmitLoanApplicationDto): Promise<void> => {
  await apiClient.post(`/api/v1/loans/submit`, data);
};

export const evaluateLoan = async (id: string): Promise<DecisionSnapshot> => {
  const response = await apiClient.post<DecisionSnapshot>(`/api/v1/validation/loans/${id}/evaluate`);
  return response.data;
};
