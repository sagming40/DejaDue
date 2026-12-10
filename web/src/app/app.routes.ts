import { Routes } from '@angular/router';
import { authGuard, guestGuard } from './core/auth/guards';

export const routes: Routes = [
  // LOGIN해야 들어가는 화면 ─ 맨 앞: 빈 주소('/')는 자식이 없는 '' 묶음에도 맞아서 홈('')이 있는 이 묶음이 먼저 잡아야 한다
  {
    path: '',
    canActivate: [authGuard],
    children: [
      { path: '', loadComponent: () => import('./home/home').then((m) => m.Home) },
      {
        path: 'settings',
        loadComponent: () => import('./settings/settings').then((m) => m.Settings),
      },
      {
        path: 'settings/account',
        loadComponent: () => import('./settings/account/account').then((m) => m.Account),
      },
    ],
  },

  // LOGIN 전 화면 ─ LOGIN되어 있으면 HOME으로
  {
    path: '',
    canActivate: [guestGuard],
    children: [
      { path: 'login', loadComponent: () => import('./account/login/login').then((m) => m.Login) },
      {
        path: 'signup',
        loadComponent: () => import('./account/signup/signup').then((m) => m.Signup),
      },
      {
        path: 'signup/sent',
        loadComponent: () => import('./account/signup-sent/signup-sent').then((m) => m.SignupSent),
      },
      {
        path: 'find-id',
        loadComponent: () => import('./account/find-id/find-id').then((m) => m.FindId),
      },
      {
        path: 'forgot-password',
        loadComponent: () =>
          import('./account/forgot-password/forgot-password').then((m) => m.ForgotPassword),
      },
    ],
  },

  // MAIL 링크가 여는 곳 ─ LOGIN 여부와 상관없이 연다
  {
    path: 'confirm-email',
    loadComponent: () =>
      import('./account/confirm-email/confirm-email').then((m) => m.ConfirmEmail),
  },
  {
    // LOGIN한 채 열어도 LINK를 잃지 않게 (1시간 짜리라 다시 받기엔 너무 번거롭다)
    path: 'reset-password',
    loadComponent: () =>
      import('./account/reset-password/reset-password').then((m) => m.ResetPassword),
  },
  {
    path: 'change-email',
    loadComponent: () => import('./account/change-email/change-email').then((m) => m.ChangeEmail),
  },

  { path: '**', redirectTo: '' }, // 없는 주소 → HOME (비로그인이면 GUARD가 LOGIN으로)
];
