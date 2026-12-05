import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideSpartanHlm } from '@spartan-ng/helm/utils';
import { routes } from './app.routes';
import { unauthorizedInterceptor } from './core/auth/unauthorized.interceptor';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes, withComponentInputBinding()), // ?userId=… 같은 값이 화면 input()으로
    provideHttpClient(withInterceptors([unauthorizedInterceptor])), // AuthService가 inject(HttpClient)로 받는다 (기본 fetch)
    provideSpartanHlm(), // helm 대화상자 · Sheet가 TOAST 위로 올라오도록
  ],
};
