import { useMutation } from '@tanstack/react-query';
import { saveLoanDraft, submitLoanApplication, evaluateLoan } from './api';
import type { SaveLoanDraftDto, SubmitLoanApplicationDto } from './types';

export const useSaveLoanDraft = () => {
  return useMutation({
    mutationFn: (data: SaveLoanDraftDto) => saveLoanDraft(data),
  });
};

export const useSubmitLoanApplication = () => {
  return useMutation({
    mutationFn: (data: SubmitLoanApplicationDto) => submitLoanApplication(data),
  });
};

export const useEvaluateLoan = () => {
  return useMutation({
    mutationFn: (id: string) => evaluateLoan(id),
  });
};
