export interface IntegrationsBranchOptionDto {
  readonly id: string;
  readonly code: string;
  readonly name: string;
}

export interface IntegrationsPayrollPeriodOptionDto {
  readonly id: string;
  readonly periodCode: string;
  readonly periodStart: string;
  readonly periodEnd: string;
  readonly status: string;
}

export interface IntegrationsOptionsDto {
  readonly branches: readonly IntegrationsBranchOptionDto[];
  readonly payrollPeriods: readonly IntegrationsPayrollPeriodOptionDto[];
  readonly ssoProviderTypes: readonly string[];
  readonly biometricVendors: readonly string[];
  readonly accountingTargetSystems: readonly string[];
  readonly glEntrySides: readonly string[];
}

export interface SsoProviderConfigDto {
  readonly id: string;
  readonly providerType: string;
  readonly displayName: string;
  readonly issuerUrl: string;
  readonly clientId: string;
  readonly metadataUrl: string | null;
  readonly isEnabled: boolean;
  readonly autoProvisionUsers: boolean;
  readonly createdAt: string;
  readonly updatedAt: string | null;
}

export interface UpsertSsoProviderConfigRequest {
  readonly id: string | null;
  readonly providerType: string;
  readonly displayName: string;
  readonly issuerUrl: string;
  readonly clientId: string;
  readonly metadataUrl: string | null;
  readonly isEnabled: boolean;
  readonly autoProvisionUsers: boolean;
}

export interface BiometricDeviceDto {
  readonly id: string;
  readonly deviceCode: string;
  readonly deviceName: string;
  readonly vendor: string;
  readonly branchId: string | null;
  readonly branchName: string | null;
  readonly ipAddress: string | null;
  readonly isActive: boolean;
  readonly lastSyncAtUtc: string | null;
  readonly createdAt: string;
}

export interface CreateBiometricDeviceRequest {
  readonly deviceCode: string;
  readonly deviceName: string;
  readonly vendor: string;
  readonly branchId: string | null;
  readonly ipAddress: string | null;
  readonly webhookSecret: string | null;
  readonly isActive: boolean;
}

export interface AccountingGlMappingDto {
  readonly id: string;
  readonly targetSystem: string;
  readonly payrollComponentCode: string;
  readonly glAccountCode: string;
  readonly glAccountName: string;
  readonly entrySide: string;
  readonly costCenterCode: string | null;
  readonly isActive: boolean;
}

export interface UpsertAccountingGlMappingRequest {
  readonly id: string | null;
  readonly targetSystem: string;
  readonly payrollComponentCode: string;
  readonly glAccountCode: string;
  readonly glAccountName: string;
  readonly entrySide: string;
  readonly costCenterCode: string | null;
  readonly isActive: boolean;
}

export interface AccountingExportLogDto {
  readonly id: string;
  readonly payrollPeriodId: string | null;
  readonly targetSystem: string;
  readonly periodCode: string;
  readonly totalDebit: number;
  readonly totalCredit: number;
  readonly entryCount: number;
  readonly status: string;
  readonly exportedAtUtc: string;
  readonly exportedByUserId: string | null;
}

export interface RunAccountingExportRequest {
  readonly payrollPeriodId: string;
  readonly targetSystem: string;
}
