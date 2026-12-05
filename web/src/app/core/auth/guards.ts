import { inject } from '@angular/core';
import { type CanActivateFn, Router } from '@angular/router';
import { Session } from './session';

// LOGIN해야 들어가는 주소
export const authGuard: CanActivateFn = async (_route, state) => {
  const session = inject(Session); // inject는 await보다 앞에서
  const router = inject(Router);
  if (await session.load()) return true;
  return router.createUrlTree(['/login'], { queryParams: { returnUrl: state.url } });
};

// LOGIN 전 화면 ─ LOGIN되어 있으면 HOME으로
export const guestGuard: CanActivateFn = async () => {
  const session = inject(Session);
  const router = inject(Router);
  return (await session.load()) ? router.createUrlTree(['/']) : true;
};

// APP 안 주소일 때만 따른다 (//evil.com · /\evil.com 막기)
export function safeReturnUrl(url: string | null | undefined): string {
  if (!url || !url.startsWith('/') || url.startsWith('//') || url.startsWith('/\\')) return '/';
  return url;
}
