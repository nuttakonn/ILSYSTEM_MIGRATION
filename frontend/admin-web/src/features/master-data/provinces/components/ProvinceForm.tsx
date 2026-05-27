import React from 'react';
import { useForm, type SubmitHandler } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import * as z from 'zod';
import type { Province, CreateProvinceDTO } from '../types';
import { useCreateProvince, useUpdateProvince } from '../queries';

const provinceSchema = z.object({
  code: z.string().min(1, 'Code is required').max(3, 'Code must be at most 3 characters'),
  nameTh: z.string().min(1, 'Thai name is required'),
  nameEn: z.string().min(1, 'English name is required'),
  isActive: z.boolean(),
});

type ProvinceFormValues = z.infer<typeof provinceSchema>;

interface ProvinceFormProps {
  initialData?: Province | null;
  onSuccess: () => void;
  onCancel: () => void;
}

export const ProvinceForm: React.FC<ProvinceFormProps> = ({ initialData, onSuccess, onCancel }) => {
  const createMutation = useCreateProvince();
  const updateMutation = useUpdateProvince();

  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<ProvinceFormValues>({
    resolver: zodResolver(provinceSchema),
    defaultValues: initialData
      ? {
          code: initialData.code,
          nameTh: initialData.nameTh,
          nameEn: initialData.nameEn,
          isActive: initialData.isActive,
        }
      : {
          code: '',
          nameTh: '',
          nameEn: '',
          isActive: true,
        },
  });

  const onSubmit: SubmitHandler<ProvinceFormValues> = async (values) => {
    try {
      if (initialData) {
        await updateMutation.mutateAsync({
          id: initialData.id,
          data: { ...values, id: initialData.id } as any,
        });
      } else {
        await createMutation.mutateAsync(values as CreateProvinceDTO);
      }
      onSuccess();
    } catch (err) {
      console.error('Submission failed:', err);
    }
  };

  return (
    <div className="bg-white p-6 rounded-lg shadow max-w-2xl mx-auto">
      <h2 className="text-2xl font-bold mb-6 text-gray-800">
        {initialData ? 'Edit Province' : 'Add New Province'}
      </h2>
      
      <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
        <div>
          <label className="block text-sm font-medium text-gray-700">Code</label>
          <input
            {...register('code')}
            className={`mt-1 block w-full rounded-md border-gray-300 shadow-sm focus:border-blue-500 focus:ring-blue-500 sm:text-sm ${
              errors.code ? 'border-red-500' : 'border'
            } p-2`}
            placeholder="e.g. BKK"
          />
          {errors.code && <p className="mt-1 text-sm text-red-500">{errors.code.message}</p>}
        </div>

        <div>
          <label className="block text-sm font-medium text-gray-700">Name (Thai)</label>
          <input
            {...register('nameTh')}
            className={`mt-1 block w-full rounded-md border-gray-300 shadow-sm focus:border-blue-500 focus:ring-blue-500 sm:text-sm ${
              errors.nameTh ? 'border-red-500' : 'border'
            } p-2`}
            placeholder="ชื่อจังหวัด (ภาษาไทย)"
          />
          {errors.nameTh && <p className="mt-1 text-sm text-red-500">{errors.nameTh.message}</p>}
        </div>

        <div>
          <label className="block text-sm font-medium text-gray-700">Name (English)</label>
          <input
            {...register('nameEn')}
            className={`mt-1 block w-full rounded-md border-gray-300 shadow-sm focus:border-blue-500 focus:ring-blue-500 sm:text-sm ${
              errors.nameEn ? 'border-red-500' : 'border'
            } p-2`}
            placeholder="Province Name (English)"
          />
          {errors.nameEn && <p className="mt-1 text-sm text-red-500">{errors.nameEn.message}</p>}
        </div>

        <div className="flex items-center">
          <input
            type="checkbox"
            {...register('isActive')}
            className="h-4 w-4 text-blue-600 focus:ring-blue-500 border-gray-300 rounded"
          />
          <label className="ml-2 block text-sm text-gray-900">Active Status</label>
        </div>

        <div className="flex justify-end space-x-3 pt-4">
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
            {isSubmitting ? 'Saving...' : initialData ? 'Update Province' : 'Create Province'}
          </button>
        </div>
      </form>
    </div>
  );
};
