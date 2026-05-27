import { useState, useEffect } from 'react';
import { v4 as uuidv4 } from 'uuid';
import { useDisburseLoan } from '../queries';

interface DisbursementPanelProps {
  loanId: number;
}

export const DisbursementPanel = ({ loanId }: DisbursementPanelProps) => {
  const [accountNumber, setAccountNumber] = useState('');
  const [idempotencyKey, setIdempotencyKey] = useState('');
  const [status, setStatus] = useState<string | null>(null);

  const disburseMutation = useDisburseLoan();

  useEffect(() => {
    setIdempotencyKey(uuidv4());
  }, []);

  const handleDisburse = async () => {
    if (!accountNumber) {
      alert('Please enter an account number');
      return;
    }

    try {
      const response = await disburseMutation.mutateAsync({
        loanId,
        accountNumber,
        idempotencyKey,
      });
      setStatus(response.status);
    } catch (error: any) {
      console.error('Disbursement failed', error);
      // If a transaction explicitly fails and needs a fresh retry, generate a new UUID
      // In this case, we'll allow the user to retry with a new key if they want, 
      // or we can just generate it here.
      setIdempotencyKey(uuidv4());
      alert('Disbursement failed. A new idempotency key has been generated for retry.');
    }
  };

  return (
    <div className="p-6 max-w-2xl mx-auto bg-white rounded-xl shadow-md space-y-4">
      <div className="border-b pb-4">
        <h2 className="text-2xl font-bold text-gray-800">Loan Disbursement</h2>
        <p className="text-sm text-gray-500">Loan ID: {loanId}</p>
      </div>

      <div className="space-y-4">
        <div>
          <label className="block text-sm font-medium text-gray-700">Account Number</label>
          <input
            type="text"
            className="mt-1 block w-full border border-gray-300 rounded-md shadow-sm p-2 focus:ring-blue-500 focus:border-blue-500"
            value={accountNumber}
            onChange={(e) => setAccountNumber(e.target.value)}
            placeholder="Enter destination account number"
            disabled={disburseMutation.isPending || disburseMutation.isSuccess}
          />
        </div>

        <div>
          <label className="block text-sm font-medium text-gray-700 text-opacity-50">Idempotency Key (Read-only)</label>
          <input
            type="text"
            className="mt-1 block w-full bg-gray-50 border border-gray-200 rounded-md shadow-sm p-2 text-xs text-gray-400"
            value={idempotencyKey}
            readOnly
          />
        </div>

        {status && (
          <div className="p-3 bg-blue-50 border border-blue-200 rounded-md text-blue-700">
            <strong>Status:</strong> {status}
          </div>
        )}

        {disburseMutation.isError && (
          <div className="p-3 bg-red-50 border border-red-200 rounded-md text-red-700">
            Disbursement failed. Please try again.
          </div>
        )}
      </div>

      <div className="pt-4 border-t flex justify-end">
        <button
          onClick={handleDisburse}
          disabled={disburseMutation.isPending || disburseMutation.isSuccess || !accountNumber}
          className="px-6 py-2 bg-blue-600 text-white font-semibold rounded hover:bg-blue-700 disabled:opacity-50 transition-colors"
        >
          {disburseMutation.isPending ? 'Processing...' : disburseMutation.isSuccess ? 'Disbursed' : 'Execute Disbursement'}
        </button>
      </div>
    </div>
  );
};
