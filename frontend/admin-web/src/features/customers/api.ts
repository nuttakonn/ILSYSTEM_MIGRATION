import { apiClient } from '../../lib/api-client';
import type { Customer, CreateCustomerDto, UpdateCustomerDto, PaginatedList } from './types';

export const getCustomers = async (params?: { search?: string; page?: number; pageSize?: number }): Promise<PaginatedList<Customer>> => {
  const response = await apiClient.get<PaginatedList<Customer>>('/api/v1/customers', { params });
  return response.data;
};

export const getCustomerById = async (id: number): Promise<Customer> => {
  const response = await apiClient.get<Customer>(`/api/v1/customers/${id}`);
  return response.data;
};

export const createCustomer = async (data: CreateCustomerDto): Promise<number> => {
  const response = await apiClient.post<number>('/api/v1/customers', data);
  return response.data;
};

export const updateCustomer = async (id: number, data: UpdateCustomerDto): Promise<void> => {
  await apiClient.put(`/api/v1/customers/${id}`, data);
};
