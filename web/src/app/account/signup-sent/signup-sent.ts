import { Component, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideCircleAlert } from '@ng-icons/lucide';
import { HlmAlertImports } from '@spartan-ng/helm/alert';
import { HlmButtonImports } from '@spartan-ng/helm/button';
import { firstValueFrom } from 'rxjs';
import { AuthService } from '../../api/auth/auth.service';
import { cooldown } from '../../core/auth/cooldown';
import { readProblem } from '../../core/auth/problem';
import { AuthLayout } from '../auth-layout/auth-layout';

// 가입 화면이 navigate의 state로 넘긴 값
interface SentState {
  userName: string;
  email: string;
}

// state는 아무 값이나 올 수 있다 ─ 두 칸이 다 문자열일 때만 믿는다
function readSent(state: unknown): SentState | null {
  const s = state as Partial<SentState> | undefined;
  return typeof s?.userName === 'string' && typeof s?.email === 'string'
    ? { userName: s.userName, email: s.email }
    : null;
}

@Component({
  imports: [RouterLink, NgIcon, HlmAlertImports, HlmButtonImports, AuthLayout],
  providers: [provideIcons({ lucideCircleAlert })],
  selector: 'app-signup-sent',
  templateUrl: './signup-sent.html',
})
export class SignupSent {
  private readonly auth = inject(AuthService);

  // 화면이 만들어질 때는 아직 이동 중 ─ 새로고침에도 남고, 주소를 직접 열면 null
  protected readonly sent = readSent(inject(Router).currentNavigation()?.extras.state);
  protected readonly resent = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly wait = cooldown(); // 메일 60초

  constructor() {
    // 가입하면서 방금 한 통 나갔다 ─ 1분 안에 다시 보내면 서버가 조용히 안 보낸다 (0018)
    if (this.sent) this.wait.start(60);
  }

  protected async resend(): Promise<void> {
    if (!this.sent) return;
    this.error.set(null);
    this.resent.set(false); // 지난번 성공 문장이 오류와 같이 남지 않게
    try {
      await firstValueFrom(this.auth.resendConfirmEmail({ userName: this.sent.userName }));
      this.resent.set(true);
      this.wait.start(60);
    } catch (err) {
      const p = readProblem(err);
      this.error.set(p.message);
      if (p.status === 429) this.wait.start(Math.max(60, p.retryAfter ?? 0));
    }
  }
}
