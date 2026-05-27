import { useMutation } from '@tanstack/react-query';
import { processRepayment } from './api';
import type { ProcessRepaymentDto, RepaymentResultDto } from './types';

export const useProcessRepayment = () => {
  return useMutation<RepaymentResultDto, Error, ProcessRepaymentDto>({
    mutationFn: processRepayment,
  });
};
