import { apiClient } from '../../lib/api-client';
import type { DisburseLoanDto, DisbursementResponse } from './types';

export const disburseLoan = async (data: DisburseLoanDto): Promise<DisbursementResponse> => {
  const response = await apiClient.post<DisbursementResponse>('/api/v1/financial/disburse', data);
  return response.data;
};
