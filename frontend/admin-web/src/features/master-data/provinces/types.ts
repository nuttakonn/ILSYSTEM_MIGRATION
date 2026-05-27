export interface Province {
  id: string;
  code: string;
  nameTh: string;
  nameEn: string;
  isActive: boolean;
}

export interface CreateProvinceDTO {
  code: string;
  nameTh: string;
  nameEn: string;
  isActive: boolean;
}

export interface UpdateProvinceDTO extends CreateProvinceDTO {
  id: string;
}
