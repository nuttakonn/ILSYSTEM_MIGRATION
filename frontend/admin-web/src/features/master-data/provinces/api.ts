import { apiClient } from '../../../lib/api-client';
import type { Province, CreateProvinceDTO, UpdateProvinceDTO } from './types';

export const getProvinces = async (): Promise<Province[]> => {
  const response = await apiClient.get<Province[]>('/api/master-data/provinces');
  return response.data;
};

export const getProvinceById = async (id: string): Promise<Province> => {
  const response = await apiClient.get<Province>(`/api/master-data/provinces/${id}`);
  return response.data;
};

export const createProvince = async (data: CreateProvinceDTO): Promise<Province> => {
  const response = await apiClient.post<Province>('/api/master-data/provinces', data);
  return response.data;
};

export const updateProvince = async (id: string, data: UpdateProvinceDTO): Promise<Province> => {
  const response = await apiClient.put<Province>(`/api/master-data/provinces/${id}`, data);
  return response.data;
};

export const deleteProvince = async (id: string): Promise<void> => {
  await apiClient.delete(`/api/master-data/provinces/${id}`);
};
