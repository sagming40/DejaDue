import { HttpErrorResponse } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { AuthService } from '../../api/auth/auth.service';
import type { MeResponse } from '../../api/model';

// 로그인 화면이 한 번만 보일 안내
export type LoginNotice = 'password-reset' | 'account-deleted' | 'session-expired';

@Injectable({ providedIn: 'root' })
export class Session {
  private readonly auth = inject(AuthService);
  private readonly _me = signal<MeResponse | null>(null);
  private loading: Promise<MeResponse | null> | null = null;
  private notice: LoginNotice | null = null;

  readonly me = this._me.asReadonly(); // 밖에서는 read only
  readonly loggedIn = computed(() => this._me() !== null);

  // 최초 1회만 SERVER에 묻고, 그 뒤로는 기억한 결과
  load(): Promise<MeResponse | null> {
    this.loading ??= this.fetch();
    return this.loading;
  }

  // LOGIN 직후 · ACCOUNT 화면에 들어올 때 · MAIL 변경 확정 뒤
  refresh(): Promise<MeResponse | null> {
    this.loading = this.fetch();
    return this.loading;
  }

  // LOGOUT · 탈퇴 · 401 ─ 이동 전에 호출한다
  clear(notice?: LoginNotice): void {
    this._me.set(null);
    this.loading = Promise.resolve(null);
    this.notice = notice ?? null;
  }

  // 꺼내면 비운다 ─ 뒤로 가기로 다시 뜨지 않는다
  takeNotice(): LoginNotice | null {
    const n = this.notice;
    this.notice = null;
    return n;
  }

  private async fetch(): Promise<MeResponse | null> {
    try {
      const me = await firstValueFrom(this.auth.getMe());
      this._me.set(me);
      return me;
    } catch (err) {
      this._me.set(null);
      // 401이 아니면 (SERVER 꺼짐 등) 기억하지 않고 다음 이동 때 다시 묻는다
      if (!(err instanceof HttpErrorResponse && err.status === 401)) this.loading = null;
      return null;
    }
  }
}
