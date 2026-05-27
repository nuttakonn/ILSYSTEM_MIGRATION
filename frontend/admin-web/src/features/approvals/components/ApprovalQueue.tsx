import { useState } from 'react';
import { useApprovalQueue, useProcessApproval } from '../queries';
import { ApprovalDecisionDialog } from './ApprovalDecisionDialog';
import type { ApprovalTask } from '../types';

export const ApprovalQueue = () => {
  const { data: tasks, isLoading, error } = useApprovalQueue();
  const processMutation = useProcessApproval();
  const [selectedTask, setSelectedTask] = useState<ApprovalTask | null>(null);

  if (isLoading) return <div className="p-8 text-center">Loading approval queue...</div>;
  if (error) return <div className="p-8 text-center text-red-600">Error loading queue</div>;

  const handleProcess = async (data: any) => {
    try {
      await processMutation.mutateAsync(data);
      setSelectedTask(null);
      alert('Approval processed successfully');
    } catch (err) {
      console.error('Failed to process approval', err);
      alert('Failed to process approval');
    }
  };

  return (
    <div className="bg-white rounded-lg shadow">
      <div className="overflow-x-auto">
        <table className="min-w-full divide-y divide-gray-200">
          <thead className="bg-gray-50">
            <tr>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Application ID</th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Level</th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Assigned To</th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Branch</th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Created At</th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">SLA Deadline</th>
              <th className="px-6 py-3 text-right text-xs font-medium text-gray-500 uppercase tracking-wider">Actions</th>
            </tr>
          </thead>
          <tbody className="bg-white divide-y divide-gray-200">
            {tasks?.map((task) => (
              <tr key={task.taskId} className="hover:bg-gray-50">
                <td className="px-6 py-4 whitespace-nowrap text-sm font-medium text-gray-900">{task.applicationId}</td>
                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">{task.level}</td>
                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">{task.assignedTo}</td>
                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">{task.assignedBranch}</td>
                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                  {new Date(task.createdAt).toLocaleDateString()}
                </td>
                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                  {new Date(task.slaDeadline).toLocaleDateString()}
                </td>
                <td className="px-6 py-4 whitespace-nowrap text-right text-sm font-medium">
                  <button
                    onClick={() => setSelectedTask(task)}
                    className="text-blue-600 hover:text-blue-900"
                  >
                    Action
                  </button>
                </td>
              </tr>
            ))}
            {(!tasks || tasks.length === 0) && (
              <tr>
                <td colSpan={7} className="px-6 py-8 text-center text-sm text-gray-500 italic">
                  No pending approval tasks found
                </td>
              </tr>
            )}
          </tbody>
        </table>
      </div>

      <ApprovalDecisionDialog
        task={selectedTask}
        onClose={() => setSelectedTask(null)}
        onConfirm={handleProcess}
        isPending={processMutation.isPending}
      />
    </div>
  );
};
