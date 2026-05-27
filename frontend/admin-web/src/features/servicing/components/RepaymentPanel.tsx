import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import * as z from 'zod';
import { v4 as uuidv4 } from 'uuid';
import { useProcessRepayment } from '../queries';
import type { RepaymentResultDto } from '../types';

const repaymentSchema = z.object({
  amount: z.number().positive('Amount must be greater than 0'),
});

type RepaymentFormValues = z.infer<typeof repaymentSchema>;

interface RepaymentPanelProps {
  loanId: number;
}

export const RepaymentPanel = ({ loanId }: RepaymentPanelProps) => {
  const [result, setResult] = useState<RepaymentResultDto | null>(null);
  const { mutateAsync: processRepayment, isPending } = useProcessRepayment();

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm<RepaymentFormValues>({
    resolver: zodResolver(repaymentSchema),
    defaultValues: {
      amount: 0,
    },
  });

  const onSubmit = async (data: RepaymentFormValues) => {
    try {
      const idempotencyKey = uuidv4();
      const response = await processRepayment({
        loanId,
        amount: data.amount,
        idempotencyKey,
      });
      setResult(response);
      reset();
    } catch (error) {
      console.error('Failed to process repayment', error);
      alert('Error processing repayment. Please try again.');
    }
  };

  return (
    <div className="space-y-6">
      <div className="p-6 bg-white rounded-xl shadow-md">
        <h2 className="text-xl font-bold text-gray-800 mb-4">Process Repayment (Loan #{loanId})</h2>
        <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
          <div>
            <label className="block text-sm font-medium text-gray-700">Repayment Amount</label>
            <input
              type="number"
              step="0.01"
              {...register('amount', { valueAsNumber: true })}
              className={`mt-1 block w-full border rounded-md shadow-sm p-2 ${
                errors.amount ? 'border-red-500' : 'border-gray-300'
              }`}
              placeholder="0.00"
            />
            {errors.amount && (
              <p className="mt-1 text-sm text-red-600">{errors.amount.message}</p>
            )}
          </div>

          <button
            type="submit"
            disabled={isPending}
            className="w-full px-4 py-2 bg-blue-600 text-white rounded hover:bg-blue-700 disabled:opacity-50 font-medium transition-colors"
          >
            {isPending ? 'Processing...' : 'Submit Repayment'}
          </button>
        </form>
      </div>

      {result && (
        <div className="p-6 bg-white rounded-xl shadow-md animate-in fade-in slide-in-from-top-4 duration-300">
          <h3 className="text-lg font-bold text-green-700 mb-4 flex items-center">
            <svg className="w-5 h-5 mr-2" fill="currentColor" viewBox="0 0 20 20">
              <path fillRule="evenodd" d="M10 18a8 8 0 100-16 8 8 0 000 16zm3.707-9.293a1 1 0 00-1.414-1.414L9 10.586 7.707 9.293a1 1 0 00-1.414 1.414l2 2a1 1 0 001.414 0l4-4z" clipRule="evenodd" />
            </svg>
            Repayment Processed Successfully
          </h3>
          <div className="space-y-2 mb-4 text-sm">
            <p><span className="font-semibold">Transaction ID:</span> {result.transactionId}</p>
            <p><span className="font-semibold">Total Amount:</span> ${result.totalAmount.toLocaleString(undefined, { minimumFractionDigits: 2 })}</p>
          </div>
          
          <div className="border rounded-lg overflow-hidden">
            <table className="min-w-full divide-y divide-gray-200">
              <thead className="bg-gray-50">
                <tr>
                  <th className="px-4 py-2 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Allocation Type</th>
                  <th className="px-4 py-2 text-right text-xs font-medium text-gray-500 uppercase tracking-wider">Amount</th>
                </tr>
              </thead>
              <tbody className="bg-white divide-y divide-gray-200">
                {result.allocations.map((allocation, index) => (
                  <tr key={index}>
                    <td className="px-4 py-2 text-sm text-gray-900">{allocation.type}</td>
                    <td className="px-4 py-2 text-sm text-gray-900 text-right">
                      ${allocation.amount.toLocaleString(undefined, { minimumFractionDigits: 2 })}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </div>
  );
};
