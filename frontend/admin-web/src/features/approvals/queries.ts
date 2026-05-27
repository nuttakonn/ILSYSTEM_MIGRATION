import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { approvalsApi } from './api';
import type { ProcessApprovalDto } from './types';

export const approvalKeys = {
  all: ['approvals'] as const,
  queue: () => [...approvalKeys.all, 'queue'] as const,
};

export const useApprovalQueue = () => {
  return useQuery({
    queryKey: approvalKeys.queue(),
    queryFn: approvalsApi.getQueue,
  });
};

export const useProcessApproval = () => {
  const queryClient = useQueryClient();
  
  return useMutation({
    mutationFn: (data: ProcessApprovalDto) => approvalsApi.process(data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: approvalKeys.queue() });
    },
  });
};
