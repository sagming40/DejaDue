import { HttpErrorResponse, type HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { Session } from './session';

// 쓰는 중에 LOGIN이 끊기면(만료 · 다른 기기에서 비밀번호 변경 · 탈퇴) LOGIN 화면으로
export const unauthorizedInterceptor: HttpInterceptorFn = (req, next) => {
  const session = inject(Session);
  const router = inject(Router);
  return next(req).pipe(
    catchError((err: unknown) => {
      // /me의 401은 "비로그인"이라는 정상 답 ─ SESSION이 다룬다
      if (
        err instanceof HttpErrorResponse &&
        err.status === 401 &&
        !req.url.endsWith('/api/auth/me')
      ) {
        const returnUrl = router.url;
        session.clear('session-expired');
        void router.navigate(['/login'], { queryParams: { returnUrl } });
      }
      return throwError(() => err); // 호출한 쪽도 실패를 알 수 있도록 다시 던진다
    }),
  );
};
