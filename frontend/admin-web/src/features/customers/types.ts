export interface Customer {
  id: number;
  citizenId: string;
  firstNameTh: string;
  lastNameTh: string;
  firstNameEn: string | null;
  lastNameEn: string | null;
  dateOfBirth: string;
  primaryPhone: string;
  isActive: boolean;
}

export interface CreateCustomerDto {
  citizenId: string;
  firstNameTh: string;
  lastNameTh: string;
  firstNameEn?: string | null;
  lastNameEn?: string | null;
  dateOfBirth: string;
  primaryPhone: string;
  isActive?: boolean;
}

export interface UpdateCustomerDto {
  firstNameTh: string;
  lastNameTh: string;
  firstNameEn?: string | null;
  lastNameEn?: string | null;
  primaryPhone: string;
  isActive?: boolean;
}

export interface PaginatedList<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
}
