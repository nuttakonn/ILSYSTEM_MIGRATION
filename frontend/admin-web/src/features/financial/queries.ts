import { useMutation } from '@tanstack/react-query';
import { disburseLoan } from './api';
import type { DisburseLoanDto } from './types';

export const useDisburseLoan = () => {
  return useMutation({
    mutationFn: (data: DisburseLoanDto) => disburseLoan(data),
  });
};
