export interface ContractorContractDto {
  id: string;
  contractNumber: string;
  contractorName: string;
  contractorType: string;
  email: string;
  taxId: string | null;
  departmentId: string | null;
  departmentName: string | null;
  startDate: string;
  endDate: string;
  billingRate: number;
  rateUnit: string;
  currency: string;
  withholdingTaxRatePercent: number;
  status: string;
}

export interface CreateContractorContractRequest {
  contractNumber: string;
  contractorName: string;
  contractorType: string;
  email: string;
  taxId: string | null;
  departmentId: string | null;
  startDate: string;
  endDate: string;
  billingRate: number;
  rateUnit: string;
  currency: string;
  withholdingTaxRatePercent: number;
}

export interface WithholdingTaxCertificateDto {
  id: string;
  certificateNumber: string;
  contractorContractId: string;
  contractNumber: string;
  contractorName: string;
  contractorTaxId: string | null;
  taxFormType: string;
  taxYear: number;
  paymentDate: string;
  grossAmount: number;
  taxWithheldAmount: number;
  netPaidAmount: number;
  status: string;
  issuedAt: string | null;
}

export interface CreateWithholdingTaxCertificateRequest {
  certificateNumber: string;
  contractorContractId: string;
  taxFormType: string;
  taxYear: number;
  paymentDate: string;
  grossAmount: number;
  taxWithheldAmount: number;
  issueImmediately: boolean;
}

export interface ForeignWorkPermitDto {
  id: string;
  employeeId: string;
  employeeCode: string;
  employeeName: string;
  passportNumber: string;
  nationality: string;
  visaType: string;
  visaNumber: string;
  visaExpiryDate: string;
  workPermitNumber: string;
  workPermitExpiryDate: string;
  ninetyDayReportDueDate: string;
  lastNinetyDayReportedAt: string | null;
  status: string;
  daysUntilVisaExpiry: number;
  daysUntilWorkPermitExpiry: number;
  daysUntilNinetyDayReport: number;
  hasExpiryAlert: boolean;
  hasNinetyDayReportAlert: boolean;
}

export interface CreateForeignWorkPermitRequest {
  employeeId: string;
  passportNumber: string;
  nationality: string;
  visaType: string;
  visaNumber: string;
  visaExpiryDate: string;
  workPermitNumber: string;
  workPermitExpiryDate: string;
  ninetyDayReportDueDate: string;
}

export interface RecordNinetyDayReportRequest {
  reportedDate: string;
}

export interface ProjectTimesheetDto {
  id: string;
  contractorContractId: string;
  contractNumber: string;
  contractorName: string;
  projectCode: string;
  projectName: string;
  workDate: string;
  hoursWorked: number;
  billableAmount: number;
  description: string;
  status: string;
  approvedAt: string | null;
}

export interface LogProjectTimesheetRequest {
  contractorContractId: string;
  projectCode: string;
  projectName: string;
  workDate: string;
  hoursWorked: number;
  billableAmount: number;
  description: string;
}

export interface ContingentLookupItemDto {
  id: string;
  code: string;
  name: string;
}

export interface ContingentLookupsDto {
  employees: ContingentLookupItemDto[];
  departments: ContingentLookupItemDto[];
}
