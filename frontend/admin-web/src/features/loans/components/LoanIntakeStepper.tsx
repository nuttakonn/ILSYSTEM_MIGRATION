import { useState } from 'react';
import { useSaveLoanDraft, useSubmitLoanApplication } from '../queries';

export const LoanIntakeStepper = () => {
  const [step, setStep] = useState(1);
  const [formData, setFormData] = useState({
    customerId: '',
    productId: '',
    amount: 0,
  });
  const [applicationId, setApplicationId] = useState<string | null>(null);

  const saveDraftMutation = useSaveLoanDraft();
  const submitMutation = useSubmitLoanApplication();

  const handleNext = () => setStep((s) => Math.min(s + 1, 3));
  const handleBack = () => setStep((s) => Math.max(s - 1, 1));

  const onSaveDraft = async () => {
    try {
      const result = await saveDraftMutation.mutateAsync({
        primaryCustomerId: formData.customerId,
        productId: formData.productId,
        requestedAmount: formData.amount,
      });
      setApplicationId(result.id);
      alert(`Draft saved! Application ID: ${result.applicationNumber}`);
      handleNext();
    } catch (error) {
      console.error('Failed to save draft', error);
      alert('Error saving draft');
    }
  };

  const onSubmit = async () => {
    if (!applicationId) return;
    try {
      await submitMutation.mutateAsync({ applicationId });
      alert('Application submitted successfully!');
      setStep(1);
      setFormData({ customerId: '', productId: '', amount: 0 });
      setApplicationId(null);
    } catch (error) {
      console.error('Failed to submit application', error);
      alert('Error submitting application');
    }
  };

  return (
    <div className="p-6 max-w-4xl mx-auto bg-white rounded-xl shadow-md space-y-4">
      <div className="flex justify-between items-center border-b pb-4">
        <h2 className="text-2xl font-bold text-gray-800">Loan Application Intake</h2>
        <div className="flex space-x-2">
          {[1, 2, 3].map((s) => (
            <div
              key={s}
              className={`w-8 h-8 rounded-full flex items-center justify-center font-bold ${
                step === s ? 'bg-blue-600 text-white' : 'bg-gray-200 text-gray-600'
              }`}
            >
              {s}
            </div>
          ))}
        </div>
      </div>

      <div className="py-8">
        {step === 1 && (
          <div className="space-y-4">
            <h3 className="text-lg font-semibold">Step 1: Customer Link</h3>
            <div>
              <label className="block text-sm font-medium text-gray-700">Customer ID</label>
              <input
                type="text"
                className="mt-1 block w-full border border-gray-300 rounded-md shadow-sm p-2"
                value={formData.customerId}
                onChange={(e) => setFormData({ ...formData, customerId: e.target.value })}
                placeholder="Enter Customer ID"
              />
            </div>
          </div>
        )}

        {step === 2 && (
          <div className="space-y-4">
            <h3 className="text-lg font-semibold">Step 2: Loan Details</h3>
            <div>
              <label className="block text-sm font-medium text-gray-700">Product ID</label>
              <input
                type="text"
                className="mt-1 block w-full border border-gray-300 rounded-md shadow-sm p-2"
                value={formData.productId}
                onChange={(e) => setFormData({ ...formData, productId: e.target.value })}
                placeholder="Enter Product ID"
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700">Requested Amount</label>
              <input
                type="number"
                className="mt-1 block w-full border border-gray-300 rounded-md shadow-sm p-2"
                value={formData.amount}
                onChange={(e) => setFormData({ ...formData, amount: Number(e.target.value) })}
              />
            </div>
          </div>
        )}

        {step === 3 && (
          <div className="space-y-4">
            <h3 className="text-lg font-semibold">Step 3: Documents</h3>
            <p className="text-gray-600 italic">Document upload placeholder for application ID: {applicationId}</p>
            <div className="p-4 border-2 border-dashed border-gray-300 rounded-lg text-center">
              Drag and drop documents here (simulation)
            </div>
          </div>
        )}
      </div>

      <div className="flex justify-between pt-4 border-t">
        <button
          onClick={handleBack}
          disabled={step === 1}
          className="px-4 py-2 bg-gray-200 text-gray-700 rounded disabled:opacity-50"
        >
          Back
        </button>
        <div className="space-x-2">
          {step === 2 && (
            <button
              onClick={onSaveDraft}
              disabled={saveDraftMutation.isPending}
              className="px-4 py-2 bg-green-600 text-white rounded hover:bg-green-700 disabled:opacity-50"
            >
              {saveDraftMutation.isPending ? 'Saving...' : 'Save Draft & Next'}
            </button>
          )}
          {step === 1 && (
            <button onClick={handleNext} className="px-4 py-2 bg-blue-600 text-white rounded hover:bg-blue-700">
              Next
            </button>
          )}
          {step === 3 && (
            <button
              onClick={onSubmit}
              disabled={submitMutation.isPending}
              className="px-4 py-2 bg-blue-600 text-white rounded hover:bg-blue-700 disabled:opacity-50"
            >
              {submitMutation.isPending ? 'Submitting...' : 'Submit Application'}
            </button>
          )}
        </div>
      </div>
    </div>
  );
};
