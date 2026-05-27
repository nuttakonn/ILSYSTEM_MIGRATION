import { apiClient } from '../../lib/api-client';
import type { ProcessRepaymentDto, RepaymentResultDto } from './types';

export const processRepayment = async (data: ProcessRepaymentDto): Promise<RepaymentResultDto> => {
  const response = await apiClient.post<RepaymentResultDto>('/api/v1/servicing/repayments', data);
  return response.data;
};
