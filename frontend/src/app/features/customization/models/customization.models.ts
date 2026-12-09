export type CustomFieldEntityName = 'EMPLOYEE' | 'LEAVE' | 'EXPENSE';

export type CustomFieldDataType = 'TEXT' | 'NUMBER' | 'DATE' | 'BOOLEAN' | 'SELECT';

export interface CustomFieldDefinitionDto {
  id: string;
  entityName: CustomFieldEntityName | string;
  fieldKey: string;
  displayLabel: string;
  dataType: CustomFieldDataType | string;
  validationSchemaJson: string;
  isRequired: boolean;
  isActive: boolean;
  sortOrder: number;
  createdAt: string;
  updatedAt: string | null;
}

export interface CreateCustomFieldRequest {
  entityName: string;
  fieldKey: string;
  displayLabel: string;
  dataType: string;
  validationSchemaJson: string | null;
  isRequired: boolean;
  isActive: boolean;
  sortOrder: number;
}

export interface TenantWebhookDto {
  id: string;
  name: string;
  targetUrl: string;
  eventTypesCsv: string;
  isActive: boolean;
  lastTriggeredAtUtc: string | null;
  createdAt: string;
}

export interface CreateTenantWebhookRequest {
  name: string;
  targetUrl: string;
  eventTypesCsv: string;
  secret: string | null;
  isActive: boolean;
}

export interface TestTriggerWebhookRequest {
  eventType?: string | null;
  payloadJson?: string | null;
}

export interface WebhookDeliveryLogDto {
  id: string;
  webhookId: string;
  webhookName: string;
  eventType: string;
  payloadJson: string;
  httpStatusCode: number;
  responseBody: string | null;
  isSuccess: boolean;
  attemptedAtUtc: string;
}
