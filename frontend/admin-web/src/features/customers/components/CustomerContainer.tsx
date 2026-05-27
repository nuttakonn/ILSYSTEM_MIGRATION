import React, { useState } from 'react';
import { CustomerList } from './CustomerList';
import { CustomerForm } from './CustomerForm';
import type { Customer } from '../types';

export const CustomerContainer: React.FC = () => {
  const [isEditing, setIsEditing] = useState(false);
  const [selectedCustomer, setSelectedCustomer] = useState<Customer | null>(null);

  const handleAdd = () => {
    setSelectedCustomer(null);
    setIsEditing(true);
  };

  const handleEdit = (customer: Customer) => {
    setSelectedCustomer(customer);
    setIsEditing(true);
  };

  const handleSuccess = () => {
    setIsEditing(false);
    setSelectedCustomer(null);
  };

  const handleCancel = () => {
    setIsEditing(false);
    setSelectedCustomer(null);
  };

  return (
    <div className="p-6">
      {isEditing ? (
        <CustomerForm
          initialData={selectedCustomer}
          onSuccess={handleSuccess}
          onCancel={handleCancel}
        />
      ) : (
        <CustomerList onAdd={handleAdd} onEdit={handleEdit} />
      )}
    </div>
  );
};
