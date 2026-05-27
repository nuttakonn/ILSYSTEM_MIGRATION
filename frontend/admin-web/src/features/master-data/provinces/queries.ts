import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import * as api from './api';
import type { UpdateProvinceDTO } from './types';

export const provinceKeys = {
  all: ['provinces'] as const,
  lists: () => [...provinceKeys.all, 'list'] as const,
  list: (filters: string) => [...provinceKeys.lists(), { filters }] as const,
  details: () => [...provinceKeys.all, 'detail'] as const,
  detail: (id: string) => [...provinceKeys.details(), id] as const,
};

export const useProvinces = () => {
  return useQuery({
    queryKey: provinceKeys.lists(),
    queryFn: api.getProvinces,
  });
};

export const useProvince = (id: string) => {
  return useQuery({
    queryKey: provinceKeys.detail(id),
    queryFn: () => api.getProvinceById(id),
    enabled: !!id,
  });
};

export const useCreateProvince = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: api.createProvince,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: provinceKeys.lists() });
    },
  });
};

export const useUpdateProvince = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: ({ id, data }: { id: string; data: UpdateProvinceDTO }) =>
      api.updateProvince(id, data),
    onSuccess: (_, variables) => {
      queryClient.invalidateQueries({ queryKey: provinceKeys.lists() });
      queryClient.invalidateQueries({ queryKey: provinceKeys.detail(variables.id) });
    },
  });
};

export const useDeleteProvince = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: api.deleteProvince,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: provinceKeys.lists() });
    },
  });
};
