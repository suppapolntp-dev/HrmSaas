export interface RecognitionBadgeDto {
  id: string;
  code: string;
  name: string;
  coreValue: string;
  description: string;
  pointsReward: number;
  isActive: boolean;
}

export interface CreateRecognitionBadgeRequest {
  code: string;
  name: string;
  coreValue: string;
  description: string;
  pointsReward: number;
  isActive: boolean;
}

export interface EmployeeRecognitionDto {
  id: string;
  senderEmployeeId: string;
  senderName: string;
  recipientEmployeeId: string;
  recipientName: string;
  badgeId: string;
  badgeName: string;
  coreValue: string;
  message: string;
  pointsAwarded: number;
  isPublic: boolean;
  sentAt: string;
}

export interface SendRecognitionRequest {
  recipientEmployeeId: string;
  badgeId: string;
  message: string;
  isPublic: boolean;
}

export interface MyEngagementSummaryDto {
  totalPointsReceived: number;
  receivedCount: number;
  sentCount: number;
}

export interface CompanyAnnouncementDto {
  id: string;
  code: string;
  title: string;
  category: string;
  contentMarkdown: string;
  isPinned: boolean;
  requiresAcknowledgement: boolean;
  targetBranchId: string | null;
  publishedByEmployeeId: string;
  publishedByName: string;
  publishedAt: string;
  expiresAt: string | null;
  readCount: number;
  hasRead: boolean;
  acknowledgedAt: string | null;
}

export interface CreateAnnouncementRequest {
  code: string;
  title: string;
  category: string;
  contentMarkdown: string;
  isPinned: boolean;
  requiresAcknowledgement: boolean;
  targetBranchId?: string | null;
  publishedAt?: string | null;
  expiresAt?: string | null;
}

export interface AnnouncementReadReceiptDto {
  announcementId: string;
  employeeId: string;
  readAt: string;
  acknowledgedAt: string | null;
  readCount: number;
  hasRead: boolean;
}

export interface PulseSurveyEnpsSummaryDto {
  totalResponses: number;
  promoters: number;
  passives: number;
  detractors: number;
  enpsScore: number;
}

export interface PulseSurveyDto {
  id: string;
  code: string;
  title: string;
  description: string;
  questionPrompt: string;
  surveyType: string;
  isAnonymous: boolean;
  startDate: string;
  endDate: string;
  status: string;
  hasResponded: boolean;
  enpsSummary: PulseSurveyEnpsSummaryDto;
}

export interface CreatePulseSurveyRequest {
  code: string;
  title: string;
  description: string;
  questionPrompt: string;
  surveyType: string;
  isAnonymous: boolean;
  startDate: string;
  endDate: string;
  publishImmediately: boolean;
}

export interface RespondPulseSurveyRequest {
  score: number;
  comment: string | null;
}
