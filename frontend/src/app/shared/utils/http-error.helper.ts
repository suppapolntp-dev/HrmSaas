import { HttpErrorResponse } from '@angular/common/http';
import { ProblemDetails } from '../models/api-response.model';

export function extractProblemDetails(error: unknown): ProblemDetails {
  if (error instanceof HttpErrorResponse) {
    const payload = error.error;
    if (isProblemDetailsPayload(payload)) {
      return {
        type: payload.type,
        title: payload.title,
        status: payload.status || error.status,
        detail: payload.detail,
        instance: payload.instance,
        traceId: payload.traceId,
        errors: payload.errors,
      };
    }

    if (error.status === 0) {
      return {
        title: 'ไม่สามารถเชื่อมต่อเซิร์ฟเวอร์ได้',
        status: 0,
        detail: 'กรุณาตรวจสอบว่า Backend API กำลังทำงานอยู่แล้วลองใหม่อีกครั้ง',
      };
    }

    return {
      title: error.statusText || 'เกิดข้อผิดพลาดในการเรียกใช้งานระบบ',
      status: error.status,
      detail: typeof payload === 'string' && payload.length > 0 ? payload : error.message,
    };
  }

  if (isProblemDetailsPayload(error)) {
    return error;
  }

  return {
    title: 'เกิดข้อผิดพลาดที่ไม่คาดคิด',
    status: 500,
    detail: 'กรุณาลองใหม่อีกครั้ง',
  };
}

export function extractProblemDetailsMessage(err: unknown, fallback: string): string {
  if (err instanceof HttpErrorResponse) {
    const body = err.error as Partial<ProblemDetails> | null;
    if (body?.detail && body.detail.trim().length > 0) {
      return body.detail;
    }
    if (body?.title && body.title.trim().length > 0) {
      return body.title;
    }
    if (body?.errors) {
      for (const messages of Object.values(body.errors)) {
        if (Array.isArray(messages) && messages.length > 0) {
          return messages[0];
        }
      }
    }
  }
  return fallback;
}

function isProblemDetailsPayload(value: unknown): value is ProblemDetails {
  if (typeof value !== 'object' || value === null) {
    return false;
  }

  const candidate = value as Partial<ProblemDetails>;
  return typeof candidate.title === 'string' && typeof candidate.status === 'number';
}
