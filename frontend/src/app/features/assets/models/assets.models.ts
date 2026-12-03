export interface CompanyAssetDto {
  id: string;
  assetTag: string;
  name: string;
  category: string;
  serialNumber: string | null;
  purchaseDate: string | null;
  purchaseCost: number | null;
  status: string;
  currentHolderEmployeeId: string | null;
  currentHolderName: string | null;
}

export interface CreateCompanyAssetRequest {
  assetTag: string;
  name: string;
  category: string;
  serialNumber: string | null;
  purchaseDate: string | null;
  purchaseCost: number | null;
}

export interface AssignAssetRequest {
  employeeId: string;
  expectedReturnDate: string | null;
  conditionOnAssign: string;
  notes: string | null;
}

export interface ReturnAssetRequest {
  conditionOnReturn: string;
  sendToMaintenance: boolean;
  notes: string | null;
}

export interface AssetAssignmentDto {
  id: string;
  assetId: string;
  assetTag: string;
  assetName: string;
  employeeId: string;
  employeeName: string;
  assignedAt: string;
  expectedReturnDate: string | null;
  returnedAt: string | null;
  conditionOnAssign: string;
  conditionOnReturn: string | null;
  notes: string | null;
}
