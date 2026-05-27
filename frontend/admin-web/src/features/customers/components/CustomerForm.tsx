import React from 'react';
import { useForm, type SubmitHandler } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import * as z from 'zod';
import type { Customer, CreateCustomerDto, UpdateCustomerDto } from '../types';
import { useCreateCustomer, useUpdateCustomer } from '../queries';

const customerSchema = z.object({
  citizenId: z.string().length(13, 'Citizen ID must be exactly 13 digits').regex(/^\d+$/, 'Must contain only digits'),
  firstNameTh: z.string().min(1, 'First Name (TH) is required'),
  lastNameTh: z.string().min(1, 'Last Name (TH) is required'),
  firstNameEn: z.string().optional(),
  lastNameEn: z.string().optional(),
  dateOfBirth: z.string().min(1, 'Date of Birth is required'),
  primaryPhone: z.string().min(9, 'Primary Phone is required'),
});

type CustomerFormValues = z.infer<typeof customerSchema>;

interface CustomerFormProps {
  initialData?: Customer | null;
  onSuccess: () => void;
  onCancel: () => void;
}

export const CustomerForm: React.FC<CustomerFormProps> = ({ initialData, onSuccess, onCancel }) => {
  const createMutation = useCreateCustomer();
  const updateMutation = useUpdateCustomer();

  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<CustomerFormValues>({
    resolver: zodResolver(customerSchema),
    defaultValues: initialData
      ? {
          citizenId: initialData.citizenId,
          firstNameTh: initialData.firstNameTh,
          lastNameTh: initialData.lastNameTh,
          firstNameEn: initialData.firstNameEn || '',
          lastNameEn: initialData.lastNameEn || '',
          dateOfBirth: new Date(initialData.dateOfBirth).toISOString().split('T')[0],
          primaryPhone: initialData.primaryPhone,
        }
      : {
          citizenId: '',
          firstNameTh: '',
          lastNameTh: '',
          firstNameEn: '',
          lastNameEn: '',
          dateOfBirth: '',
          primaryPhone: '',
        },
  });

  const onSubmit: SubmitHandler<CustomerFormValues> = async (values) => {
    try {
      if (initialData) {
        // Prepare Update DTO
        const updateData: UpdateCustomerDto = {
          firstNameTh: values.firstNameTh,
          lastNameTh: values.lastNameTh,
          firstNameEn: values.firstNameEn,
          lastNameEn: values.lastNameEn,
          primaryPhone: values.primaryPhone,
        };
        await updateMutation.mutateAsync({
          id: initialData.id,
          data: updateData,
        });
      } else {
        // Prepare Create DTO
        const createData: CreateCustomerDto = {
          citizenId: values.citizenId,
          firstNameTh: values.firstNameTh,
          lastNameTh: values.lastNameTh,
          firstNameEn: values.firstNameEn,
          lastNameEn: values.lastNameEn,
          dateOfBirth: new Date(values.dateOfBirth).toISOString(),
          primaryPhone: values.primaryPhone,
        };
        await createMutation.mutateAsync(createData);
      }
      onSuccess();
    } catch (err) {
      console.error('Submission failed:', err);
      alert('Validation or API error occurred.');
    }
  };

  return (
    <div className="bg-white p-6 rounded-lg shadow max-w-3xl mx-auto">
      <h2 className="text-2xl font-bold mb-6 text-gray-800">
        {initialData ? 'Edit Customer' : 'Add New Customer'}
      </h2>
      
      <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <div>
            <label className="block text-sm font-medium text-gray-700">Citizen ID</label>
            <input
              {...register('citizenId')}
              disabled={!!initialData} // Citizen ID is usually immutable after creation
              className={`mt-1 block w-full rounded-md border-gray-300 shadow-sm focus:border-blue-500 focus:ring-blue-500 sm:text-sm ${
                errors.citizenId ? 'border-red-500' : 'border'
              } p-2 ${initialData ? 'bg-gray-100' : ''}`}
            />
            {errors.citizenId && <p className="mt-1 text-sm text-red-500">{errors.citizenId.message}</p>}
          </div>

          <div>
            <label className="block text-sm font-medium text-gray-700">Date of Birth</label>
            <input
              type="date"
              {...register('dateOfBirth')}
              className={`mt-1 block w-full rounded-md border-gray-300 shadow-sm focus:border-blue-500 focus:ring-blue-500 sm:text-sm ${
                errors.dateOfBirth ? 'border-red-500' : 'border'
              } p-2`}
            />
            {errors.dateOfBirth && <p className="mt-1 text-sm text-red-500">{errors.dateOfBirth.message}</p>}
          </div>

          <div>
            <label className="block text-sm font-medium text-gray-700">First Name (TH)</label>
            <input
              {...register('firstNameTh')}
              className={`mt-1 block w-full rounded-md border-gray-300 shadow-sm focus:border-blue-500 focus:ring-blue-500 sm:text-sm ${
                errors.firstNameTh ? 'border-red-500' : 'border'
              } p-2`}
            />
            {errors.firstNameTh && <p className="mt-1 text-sm text-red-500">{errors.firstNameTh.message}</p>}
          </div>

          <div>
            <label className="block text-sm font-medium text-gray-700">Last Name (TH)</label>
            <input
              {...register('lastNameTh')}
              className={`mt-1 block w-full rounded-md border-gray-300 shadow-sm focus:border-blue-500 focus:ring-blue-500 sm:text-sm ${
                errors.lastNameTh ? 'border-red-500' : 'border'
              } p-2`}
            />
            {errors.lastNameTh && <p className="mt-1 text-sm text-red-500">{errors.lastNameTh.message}</p>}
          </div>
          
          <div>
            <label className="block text-sm font-medium text-gray-700">First Name (EN)</label>
            <input
              {...register('firstNameEn')}
              className="mt-1 block w-full rounded-md border-gray-300 shadow-sm focus:border-blue-500 focus:ring-blue-500 sm:text-sm border p-2"
            />
          </div>

          <div>
            <label className="block text-sm font-medium text-gray-700">Last Name (EN)</label>
            <input
              {...register('lastNameEn')}
              className="mt-1 block w-full rounded-md border-gray-300 shadow-sm focus:border-blue-500 focus:ring-blue-500 sm:text-sm border p-2"
            />
          </div>

          <div>
            <label className="block text-sm font-medium text-gray-700">Primary Phone</label>
            <input
              {...register('primaryPhone')}
              className={`mt-1 block w-full rounded-md border-gray-300 shadow-sm focus:border-blue-500 focus:ring-blue-500 sm:text-sm ${
                errors.primaryPhone ? 'border-red-500' : 'border'
              } p-2`}
            />
            {errors.primaryPhone && <p className="mt-1 text-sm text-red-500">{errors.primaryPhone.message}</p>}
          </div>
        </div>

        <div className="flex justify-end space-x-3 pt-4 border-t">
          <button
            type="button"
            onClick={onCancel}
            className="bg-gray-100 text-gray-700 px-4 py-2 rounded hover:bg-gray-200 transition-colors"
          >
            Cancel
          </button>
          <button
            type="submit"
            disabled={isSubmitting}
            className="bg-blue-600 text-white px-4 py-2 rounded hover:bg-blue-700 transition-colors disabled:bg-blue-400"
          >
            {isSubmitting ? 'Saving...' : initialData ? 'Update Customer' : 'Create Customer'}
          </button>
        </div>
      </form>
    </div>
  );
};
