export interface ApprovalTask {
  taskId: string;
  applicationId: string;
  level: number;
  assignedTo: string;
  assignedBranch: string;
  createdAt: string;
  slaDeadline: string;
  concurrencyToken: string;
}

export interface ProcessApprovalDto {
  applicationId: string;
  taskId: string;
  isApproved: boolean;
  isRework: boolean;
  notes: string;
  concurrencyToken: string;
}
