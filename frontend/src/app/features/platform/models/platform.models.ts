export interface SaasPlanDto {
  id: string;
  code: string;
  name: string;
  monthlyPricePerSeat: number;
  baseMonthlyFee: number;
  currency: string;
  maxEmployees: number;
  includedModulesCsv: string;
  isActive: boolean;
}

export interface CreateSaasPlanRequest {
  code: string;
  name: string;
  monthlyPricePerSeat: number;
  baseMonthlyFee: number;
  currency: string;
  maxEmployees: number;
  includedModulesCsv: string;
  isActive: boolean;
}

export interface UpdateSaasPlanRequest {
  name: string;
  monthlyPricePerSeat: number;
  baseMonthlyFee: number;
  maxEmployees: number;
  includedModulesCsv: string;
  isActive: boolean;
}

export interface TenantSubscriptionDto {
  id: string;
  tenantId: string;
  tenantCode: string;
  tenantName: string;
  tenantStatus: string;
  saasPlanId: string;
  planCode: string;
  planName: string;
  status: string;
  billingCycle: string;
  startDate: string;
  nextBillingDate: string;
  activeSeatLimit: number;
  activeEmployeeCount: number;
  monthlyPricePerSeat: number;
  baseMonthlyFee: number;
  currency: string;
}

export interface ProvisionTenantRequest {
  tenantCode: string;
  tenantName: string;
  companyCode: string;
  companyLegalName: string;
  taxId?: string | null;
  ssoEmployerCode?: string | null;
  saasPlanId: string;
  billingCycle: string;
  subscriptionStatus: string;
}

export interface UpdateTenantSubscriptionRequest {
  saasPlanId: string;
  billingCycle: string;
  status: string;
  activeSeatLimit: number;
}

export interface TenantFeatureFlagDto {
  id: string;
  tenantId: string;
  tenantCode: string;
  tenantName: string;
  moduleKey: string;
  isEnabled: boolean;
  updatedReason: string | null;
  updatedAt: string | null;
}

export interface UpsertTenantFeatureFlagRequest {
  tenantId: string;
  moduleKey: string;
  isEnabled: boolean;
  updatedReason?: string | null;
}

export interface TenantBillingSnapshotDto {
  id: string;
  tenantId: string;
  tenantCode: string;
  tenantName: string;
  saasPlanId: string;
  planCode: string;
  planName: string;
  billingMonth: string;
  activeEmployeeCount: number;
  pricePerSeat: number;
  baseFee: number;
  totalAmount: number;
  currency: string;
  status: string;
  generatedAtUtc: string;
}

export interface GenerateBillingSnapshotRequest {
  tenantId: string;
  billingMonth: string;
}
