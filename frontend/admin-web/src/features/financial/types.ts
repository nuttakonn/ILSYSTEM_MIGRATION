export interface DisburseLoanDto {
  loanId: number;
  accountNumber: string;
  idempotencyKey: string;
}

export interface DisbursementResponse {
  status: string;
}
