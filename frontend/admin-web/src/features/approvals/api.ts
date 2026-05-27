import { apiClient } from '../../lib/api-client';
import type { ApprovalTask, ProcessApprovalDto } from './types';

export const approvalsApi = {
  getQueue: async (): Promise<ApprovalTask[]> => {
    const response = await apiClient.get<ApprovalTask[]>('/api/v1/approvals/queue');
    return response.data;
  },

  process: async (data: ProcessApprovalDto): Promise<void> => {
    await apiClient.post('/api/v1/approvals/process', data);
  },
};
