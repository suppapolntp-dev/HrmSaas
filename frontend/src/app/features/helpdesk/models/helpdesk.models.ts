export interface HrSlaPolicyDto {
  id: string;
  code: string;
  name: string;
  category: string;
  priority: string;
  firstResponseHours: number;
  resolutionHours: number;
  isActive: boolean;
}

export interface CreateHrSlaPolicyRequest {
  code: string;
  name: string;
  category: string;
  priority: string;
  firstResponseHours: number;
  resolutionHours: number;
  isActive: boolean;
}

export interface HrTicketDto {
  id: string;
  ticketNumber: string;
  requesterEmployeeId: string;
  requesterEmployeeCode: string;
  requesterEmployeeName: string;
  assignedToEmployeeId: string | null;
  assignedToEmployeeName: string | null;
  slaPolicyId: string | null;
  slaPolicyName: string | null;
  category: string;
  priority: string;
  subject: string;
  description: string;
  status: string;
  slaDueAt: string | null;
  firstRespondedAt: string | null;
  resolvedAt: string | null;
  createdAt: string;
}

export interface CreateHrTicketRequest {
  category: string;
  priority: string;
  subject: string;
  description: string;
}

export interface HrTicketCommentDto {
  id: string;
  ticketId: string;
  authorEmployeeId: string;
  authorEmployeeName: string;
  commentText: string;
  isInternalNote: boolean;
  postedAt: string;
}

export interface AddHrTicketCommentRequest {
  commentText: string;
  isInternalNote: boolean;
}

export interface KnowledgeArticleDto {
  id: string;
  code: string;
  category: string;
  title: string;
  summary: string;
  contentMarkdown: string;
  isPublished: boolean;
  publishedAt: string | null;
  viewCount: number;
}

export interface CreateKnowledgeArticleRequest {
  code: string;
  category: string;
  title: string;
  summary: string;
  contentMarkdown: string;
  isPublished: boolean;
}

export interface GeneratedHrLetterDto {
  id: string;
  letterNumber: string;
  employeeId: string;
  employeeCode: string;
  employeeName: string;
  hireDate: string;
  letterType: string;
  purpose: string;
  languageCode: string;
  status: string;
  issuedByEmployeeId: string | null;
  issuedByEmployeeName: string | null;
  issuedAt: string | null;
  signatureHash: string | null;
}

export interface GenerateHrLetterRequest {
  employeeId: string | null;
  letterType: string;
  purpose: string;
  languageCode: string;
  autoIssue: boolean;
}
