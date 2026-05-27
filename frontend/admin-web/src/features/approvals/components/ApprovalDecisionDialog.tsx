import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import * as z from 'zod';
import type { ApprovalTask, ProcessApprovalDto } from '../types';

const schema = z.object({
  notes: z.string().min(1, 'Notes are required'),
});

type FormData = z.infer<typeof schema>;

interface Props {
  task: ApprovalTask | null;
  onClose: () => void;
  onConfirm: (data: ProcessApprovalDto) => void;
  isPending: boolean;
}

export const ApprovalDecisionDialog = ({ task, onClose, onConfirm, isPending }: Props) => {
  const {
    register,
    handleSubmit,
    formState: { errors },
    reset,
  } = useForm<FormData>({
    resolver: zodResolver(schema),
    defaultValues: { notes: '' },
  });

  if (!task) return null;

  const handleAction = (isApproved: boolean, isRework: boolean) => {
    handleSubmit((data) => {
      onConfirm({
        applicationId: task.applicationId,
        taskId: task.taskId,
        isApproved,
        isRework,
        notes: data.notes,
        concurrencyToken: task.concurrencyToken,
      });
      reset();
    })();
  };

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/50 p-4">
      <div className="w-full max-w-md bg-white rounded-lg shadow-xl">
        <div className="p-6">
          <h3 className="text-xl font-bold text-gray-900 mb-2">Process Approval</h3>
          <p className="text-sm text-gray-500 mb-4">
            Application: <span className="font-mono">{task.applicationId}</span><br />
            Level: <span className="font-semibold">{task.level}</span>
          </p>

          <div className="space-y-4">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">
                Notes
              </label>
              <textarea
                {...register('notes')}
                className={`w-full border rounded-md p-2 h-24 ${
                  errors.notes ? 'border-red-500' : 'border-gray-300'
                }`}
                placeholder="Enter approval/rejection notes..."
              />
              {errors.notes && (
                <p className="mt-1 text-sm text-red-600">{errors.notes.message}</p>
              )}
            </div>
          </div>
        </div>

        <div className="bg-gray-50 px-6 py-4 rounded-b-lg flex flex-wrap gap-2 justify-end">
          <button
            type="button"
            onClick={onClose}
            className="px-4 py-2 text-sm font-medium text-gray-700 bg-white border border-gray-300 rounded-md hover:bg-gray-50"
            disabled={isPending}
          >
            Cancel
          </button>
          <button
            type="button"
            onClick={() => handleAction(false, true)}
            className="px-4 py-2 text-sm font-medium text-white bg-amber-500 rounded-md hover:bg-amber-600 disabled:opacity-50"
            disabled={isPending}
          >
            Rework
          </button>
          <button
            type="button"
            onClick={() => handleAction(false, false)}
            className="px-4 py-2 text-sm font-medium text-white bg-red-600 rounded-md hover:bg-red-700 disabled:opacity-50"
            disabled={isPending}
          >
            Reject
          </button>
          <button
            type="button"
            onClick={() => handleAction(true, false)}
            className="px-4 py-2 text-sm font-medium text-white bg-green-600 rounded-md hover:bg-green-700 disabled:opacity-50"
            disabled={isPending}
          >
            Approve
          </button>
        </div>
      </div>
    </div>
  );
};
