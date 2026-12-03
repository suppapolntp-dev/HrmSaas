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
