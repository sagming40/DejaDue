import { HttpErrorResponse } from '@angular/common/http';
import type { HttpValidationProblemDetails } from '../../api/model';

// 화면이 사용하는 ERROR 모양 하나
export interface Problem {
  status: number; // 0 = SERVER에 닿지 못함
  message: string | null; // FORM 위에 띄울 문장
  errors: Record<string, string[]>; // 칸별 문장 (camelCase 칸 이름)
  retryAfter: number | null; // 429일 때 기다릴 시간(sec)
}

const OFFLINE = '서버에 연결할 수 없습니다. 잠시 후 다시 시도해 주세요.';
const SERVER_ERROR = '일시적인 오류가 발생했습니다. 잠시 후 다시 시도해 주세요.';

export function readProblem(err: unknown): Problem {
  if (!(err instanceof HttpErrorResponse)) {
    return { status: 0, message: SERVER_ERROR, errors: {}, retryAfter: null };
  }
  const body = (err.error ?? {}) as HttpValidationProblemDetails;
  const errors = body.errors ?? {};
  const hasErrors = Object.keys(errors).length > 0;
  const retry = Number(err.headers.get('Retry-After'));

  let message: string | null;
  if (err.status === 0) message = OFFLINE;
  else if (err.status >= 500)
    message = SERVER_ERROR; // 5xx는 내부 문장을 보내지 않는다
  else if (hasErrors)
    message = null; // 이때 title은 영어 기본 문장
  else message = body.title ?? SERVER_ERROR;

  return {
    status: err.status,
    message,
    errors,
    retryAfter: Number.isFinite(retry) && retry > 0 ? retry : null,
  };
}
