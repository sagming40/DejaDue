import { Component, inject, input, signal } from '@angular/core';
import {
  type FieldTree,
  FormField,
  FormRoot,
  type TreeValidationResult,
  form,
  required,
} from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideCircleAlert, lucideEye, lucideEyeOff, lucideInfo } from '@ng-icons/lucide';
import { HlmAlertImports } from '@spartan-ng/helm/alert';
import { HlmButtonImports } from '@spartan-ng/helm/button';
import { HlmCardImports } from '@spartan-ng/helm/card';
import { HlmFieldImports } from '@spartan-ng/helm/field';
import { HlmInputImports } from '@spartan-ng/helm/input';
import { HlmSwitchImports } from '@spartan-ng/helm/switch';
import { firstValueFrom } from 'rxjs';
import { AuthService } from '../../api/auth/auth.service';
import type { LoginRequest } from '../../api/model';
import { cooldown } from '../../core/auth/cooldown';
import { safeReturnUrl } from '../../core/auth/guards';
import { readProblem } from '../../core/auth/problem';
import { type LoginNotice, Session } from '../../core/auth/session';

const NOTICES: Record<LoginNotice, string> = {
  'password-reset': '비밀번호를 변경했습니다. 새 비밀번호로 로그인해 주세요.',
  'account-deleted': '탈퇴가 완료되었습니다. 그동안 이용해 주셔서 감사합니다.',
  'session-expired': '로그인이 만료되었습니다. 다시 로그인해 주세요.',
};

@Component({
  imports: [
    FormRoot,
    FormField,
    RouterLink,
    NgIcon,
    HlmAlertImports,
    HlmButtonImports,
    HlmCardImports,
    HlmFieldImports,
    HlmInputImports,
    HlmSwitchImports,
  ],
  providers: [provideIcons({ lucideCircleAlert, lucideInfo, lucideEye, lucideEyeOff })],
  selector: 'app-login',
  templateUrl: './login.html',
})
export class Login {
  private readonly auth = inject(AuthService);
  private readonly session = inject(Session);
  private readonly router = inject(Router);

  readonly returnUrl = input<string>(); // ?returnUrl= 이 바로 들어온다 (WithComponentInputBinding)

  private readonly taken = this.session.takeNotice(); // 꺼내면 SESSION에서 사라진다
  protected readonly notice = signal(this.taken ? NOTICES[this.taken] : null);
  protected readonly error = signal<string | null>(null); // FORM 위 빨간 알림 (SERVER title)
  protected readonly unconfirmedId = signal<string | null>(null); // 403 ─ 확인 메일을 다시 보낼 ID
  protected readonly resent = signal(false);
  protected readonly showPassword = signal(false);
  protected readonly loginWait = cooldown(); // 429 Retry-After
  protected readonly resendWait = cooldown(); // 메일 60 sec

  private readonly model = signal<LoginRequest>({ userName: '', password: '', rememberMe: true });
  protected readonly loginForm = form(
    this.model,
    (p) => {
      required(p.userName, { message: 'ID를 입력해 주세요.' }); // SERVER LoginRequest와 같은 문장
      required(p.password, { message: '비밀번호를 입력해 주세요.' });
    },
    { submission: { action: (f) => this.login(f) } }, // [formRoot]가 submit 때 부른다
  );

  // 칸 아래 띄울 첫 오류 ─ 건드린 칸만 (submit은 모든 칸을 touched로)
  protected errorOf(field: FieldTree<string>): string | null {
    const s = field();
    return s.touched() && s.invalid() ? (s.errors()[0]?.message ?? null) : null;
  }

  private async login(f: FieldTree<LoginRequest>): Promise<TreeValidationResult> {
    this.notice.set(null);
    this.error.set(null);
    this.unconfirmedId.set(null);
    this.resent.set(false);
    const req = f().value();

    try {
      await firstValueFrom(this.auth.login(req));
    } catch (err) {
      const p = readProblem(err);
      if (p.status === 403) {
        this.unconfirmedId.set(req.userName); // 비밀번호를 맞힌 사람에게만 오는 답
        return undefined;
      }
      if (p.retryAfter) this.loginWait.start(p.retryAfter); // 잠금(5분)은 Retry-After가 없다 ─ BUTTON은 막지 않음
      this.error.set(p.message);
      const fields: Partial<Record<string, FieldTree<string>>> = {
        userName: f.userName,
        password: f.password,
      }; // 모르는 칸 이름이면 undefined
      return Object.entries(p.errors).flatMap(([key, messages]) => {
        const fieldTree = fields[key];
        return fieldTree ? messages.map((message) => ({ fieldTree, kind: 'server', message })) : [];
      });
    }

    await this.session.refresh(); // 이동 전에 /me ─ guestGuard가 옛 답(비로그인)을 사용하지 않도록
    await this.router.navigateByUrl(safeReturnUrl(this.returnUrl()));
    return undefined;
  }

  protected async resend(): Promise<void> {
    const userName = this.unconfirmedId();
    if (!userName) return;
    this.error.set(null);
    try {
      await firstValueFrom(this.auth.resendConfirmEmail({ userName }));
      this.resent.set(true);
      this.resendWait.start(60);
    } catch (err) {
      const p = readProblem(err);
      this.error.set(p.message);
      if (p.status === 429) this.resendWait.start(Math.max(60, p.retryAfter ?? 0));
    }
  }
}
