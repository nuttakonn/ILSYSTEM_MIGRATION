export interface RepaymentAllocationDto {
  type: string;
  amount: number;
}

export interface ProcessRepaymentDto {
  loanId: number;
  amount: number;
  idempotencyKey: string;
}

export interface RepaymentResultDto {
  transactionId: string;
  totalAmount: number;
  allocations: RepaymentAllocationDto[];
}
