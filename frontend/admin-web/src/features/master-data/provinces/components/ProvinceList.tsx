import React from 'react';
import { useProvinces, useDeleteProvince } from '../queries';
import type { Province } from '../types';

interface ProvinceListProps {
  onEdit: (province: Province) => void;
  onAdd: () => void;
}

export const ProvinceList: React.FC<ProvinceListProps> = ({ onEdit, onAdd }) => {
  const { data: provinces, isLoading, error } = useProvinces();
  const deleteMutation = useDeleteProvince();

  const handleDelete = async (id: string) => {
    if (window.confirm('Are you sure you want to delete this province?')) {
      try {
        await deleteMutation.mutateAsync(id);
      } catch (err) {
        console.error('Failed to delete:', err);
      }
    }
  };

  if (isLoading) return <div className="p-4">Loading provinces...</div>;
  if (error) return <div className="p-4 text-red-500">Error loading provinces</div>;

  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <h2 className="text-2xl font-bold text-gray-800">Provinces</h2>
        <button
          onClick={onAdd}
          className="bg-blue-600 text-white px-4 py-2 rounded hover:bg-blue-700 transition-colors"
        >
          Add Province
        </button>
      </div>

      <div className="overflow-x-auto bg-white rounded-lg shadow">
        <table className="min-w-full divide-y divide-gray-200">
          <thead className="bg-gray-50">
            <tr>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Code</th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Name (TH)</th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Name (EN)</th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Status</th>
              <th className="px-6 py-3 text-right text-xs font-medium text-gray-500 uppercase tracking-wider">Actions</th>
            </tr>
          </thead>
          <tbody className="bg-white divide-y divide-gray-200">
            {provinces?.map((province) => (
              <tr key={province.id}>
                <td className="px-6 py-4 whitespace-nowrap text-sm font-medium text-gray-900">{province.code}</td>
                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">{province.nameTh}</td>
                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">{province.nameEn}</td>
                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                  <span className={`px-2 inline-flex text-xs leading-5 font-semibold rounded-full ${province.isActive ? 'bg-green-100 text-green-800' : 'bg-red-100 text-red-800'}`}>
                    {province.isActive ? 'Active' : 'Inactive'}
                  </span>
                </td>
                <td className="px-6 py-4 whitespace-nowrap text-right text-sm font-medium">
                  <button
                    onClick={() => onEdit(province)}
                    className="text-blue-600 hover:text-blue-900 mr-4"
                  >
                    Edit
                  </button>
                  <button
                    onClick={() => handleDelete(province.id)}
                    className="text-red-600 hover:text-red-900"
                  >
                    Delete
                  </button>
                </td>
              </tr>
            ))}
            {provinces?.length === 0 && (
              <tr>
                <td colSpan={5} className="px-6 py-10 text-center text-gray-500">
                  No provinces found.
                </td>
              </tr>
            )}
          </tbody>
        </table>
      </div>
    </div>
  );
};
