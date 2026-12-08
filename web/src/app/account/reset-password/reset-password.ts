import { Component, computed, inject, input, signal } from '@angular/core';
import {
  type FieldTree,
  FormField,
  FormRoot,
  type TreeValidationResult,
  form,
} from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideCircleAlert, lucideEye, lucideEyeOff } from '@ng-icons/lucide';
import { HlmAlertImports } from '@spartan-ng/helm/alert';
import { HlmButtonImports } from '@spartan-ng/helm/button';
import { HlmFieldImports } from '@spartan-ng/helm/field';
import { HlmInputImports } from '@spartan-ng/helm/input';
import { firstValueFrom } from 'rxjs';
import { AuthService } from '../../api/auth/auth.service';
import { cooldown } from '../../core/auth/cooldown';
import { newPasswordRules } from '../../core/auth/password-rules';
import { readProblem } from '../../core/auth/problem';
import { Session } from '../../core/auth/session';
import { AuthLayout } from '../auth-layout/auth-layout';

interface ResetModel {
  newPassword: string;
  confirm: string; // 화면에만 있는 칸
}

@Component({
  imports: [
    FormRoot,
    FormField,
    RouterLink,
    NgIcon,
    HlmAlertImports,
    HlmButtonImports,
    HlmFieldImports,
    HlmInputImports,
    AuthLayout,
  ],
  providers: [provideIcons({ lucideCircleAlert, lucideEye, lucideEyeOff })],
  selector: 'app-reset-password',
  templateUrl: './reset-password.html',
})
export class ResetPassword {
  private readonly auth = inject(AuthService);
  private readonly session = inject(Session);
  private readonly router = inject(Router);

  // 메일 링크의 ?userId=…&code=… (withComponentInputBinding)
  readonly userId = input<string>();
  readonly code = input<string>();

  private readonly linkRejected = signal(false); // 서버가 링크 오류라고 답함
  // 값이 비었으면 서버에 묻지 않고 바로 만료 화면 ─ 토큰이 맞는지는 보내 봐야 안다
  protected readonly badLink = computed(
    () => this.linkRejected() || !this.userId() || !this.code(),
  );

  protected readonly error = signal<string | null>(null);
  protected readonly showPassword = signal(false);
  protected readonly wait = cooldown(); // 429 Retry-After

  private readonly model = signal<ResetModel>({ newPassword: '', confirm: '' });
  protected readonly resetForm = form(
    this.model,
    (p) => newPasswordRules(p.newPassword, p.confirm), // 가입 · 변경과 같은 규칙
    { submission: { action: (f) => this.reset(f) } },
  );

  protected errorOf(field: FieldTree<string>): string | null {
    const s = field();
    return s.touched() && s.invalid() ? (s.errors()[0]?.message ?? null) : null;
  }

  private async reset(f: FieldTree<ResetModel>): Promise<TreeValidationResult> {
    this.error.set(null);
    const userId = this.userId() ?? '';
    const code = this.code() ?? '';

    try {
      await firstValueFrom(
        this.auth.resetPassword({ userId, code, newPassword: f.newPassword().value() }),
      );
    } catch (err) {
      const p = readProblem(err);
      const ruleErrors = p.errors['newPassword'] ?? [];
      // 비밀번호 규칙 위반만 폼에 남긴다 ─ 서버가 스탬프를 안 바꿔 같은 링크를 다시 쓸 수 있다
      if (p.status === 400 && ruleErrors.length) {
        return ruleErrors.map((message) => ({ fieldTree: f.newPassword, kind: 'server', message }));
      }
      // 그 밖의 400(토큰 틀림 · 만료 · 이미 씀 · 링크 칸 비어 있음)은 링크 문제
      if (p.status === 400) {
        this.linkRejected.set(true);
        return undefined;
      }
      // 연결 안 됨 · 5xx · 429 ─ 링크는 멀쩡할 수 있다, 폼에 남아 다시 누른다
      if (p.retryAfter) this.wait.start(p.retryAfter);
      this.error.set(p.message);
      return undefined;
    }

    // 다른 기기 로그인은 서버가 끊는다 ─ 이 브라우저도 새 비밀번호로 다시 로그인
    this.session.clear('password-reset');
    await this.router.navigateByUrl('/login');
    return undefined;
  }
}
