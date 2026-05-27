import React, { useState } from 'react';
import { ProvinceList } from './ProvinceList';
import { ProvinceForm } from './ProvinceForm';
import type { Province } from '../types';

export const ProvinceContainer: React.FC = () => {
  const [isEditing, setIsEditing] = useState(false);
  const [selectedProvince, setSelectedProvince] = useState<Province | null>(null);

  const handleAdd = () => {
    setSelectedProvince(null);
    setIsEditing(true);
  };

  const handleEdit = (province: Province) => {
    setSelectedProvince(province);
    setIsEditing(true);
  };

  const handleSuccess = () => {
    setIsEditing(false);
    setSelectedProvince(null);
  };

  const handleCancel = () => {
    setIsEditing(false);
    setSelectedProvince(null);
  };

  return (
    <div className="p-6">
      {isEditing ? (
        <ProvinceForm
          initialData={selectedProvince}
          onSuccess={handleSuccess}
          onCancel={handleCancel}
        />
      ) : (
        <ProvinceList onAdd={handleAdd} onEdit={handleEdit} />
      )}
    </div>
  );
};
