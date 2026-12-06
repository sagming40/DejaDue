import { Component, inject, signal } from '@angular/core';
import {
  type FieldTree,
  FormField,
  FormRoot,
  type TreeValidationResult,
  email,
  form,
  maxLength,
  minLength,
  pattern,
  required,
  validate,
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
import type { SignupRequest } from '../../api/model';
import { cooldown } from '../../core/auth/cooldown';
import { readProblem } from '../../core/auth/problem';
import { AuthLayout } from '../auth-layout/auth-layout';

// 서버로 보내는 세 칸 + 화면에만 있는 확인 칸
type SignupModel = SignupRequest & { confirm: string };

// 서버 SpecialCharPasswordValidator와 같은 범위 ─ 공백을 뺀 ASCII 기호
const SPECIAL = /[!-\/:-@\[-`{-~]/;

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
  selector: 'app-signup',
  templateUrl: './signup.html',
})
export class Signup {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  protected readonly open = signal<boolean | null>(null); // null = 아직 모름
  protected readonly error = signal<string | null>(null);
  protected readonly showPassword = signal(false);
  protected readonly wait = cooldown(); // 429 Retry-After

  private readonly model = signal<SignupModel>({
    userName: '',
    email: '',
    password: '',
    confirm: '',
  });
  protected readonly signupForm = form(
    this.model,
    (p) => {
      // 문장은 서버 SignupRequest · 비밀번호 검사기와 같게
      required(p.userName, { message: 'ID를 입력해 주세요.' });
      pattern(p.userName, /^[a-z0-9]{4,20}$/, {
        message: 'ID는 영문 소문자와 숫자 4 ~ 20자로 입력해 주세요.',
      });
      required(p.email, { message: '이메일 주소를 입력해 주세요.' });
      email(p.email, { message: '이메일 형식이 올바르지 않습니다.' });
      required(p.password, { message: '비밀번호를 입력해 주세요.' });
      minLength(p.password, 12, { message: '비밀번호는 12 ~ 128자로 입력해 주세요.' });
      maxLength(p.password, 128, { message: '비밀번호는 12 ~ 128자로 입력해 주세요.' });
      pattern(p.password, SPECIAL, { message: '특수문자(!@#$ 등)를 1자 이상 넣어 주세요.' });
      // 두 칸 비교 ─ 비어 있어도 "일치하지 않습니다"
      validate(p.confirm, ({ value, valueOf }) =>
        value() === valueOf(p.password)
          ? undefined
          : { kind: 'mismatch', message: '비밀번호가 일치하지 않습니다.' },
      );
    },
    { submission: { action: (f) => this.signup(f) } },
  );

  constructor() {
    void this.loadStatus();
  }

  // 실패하면 폼을 보인다 ─ 진짜 오류는 가입 버튼을 누를 때 나온다
  private async loadStatus(): Promise<void> {
    try {
      const s = await firstValueFrom(this.auth.getSignupStatus());
      this.open.set(s.open);
    } catch {
      this.open.set(true);
    }
  }

  protected errorOf(field: FieldTree<string>): string | null {
    const s = field();
    return s.touched() && s.invalid() ? (s.errors()[0]?.message ?? null) : null;
  }

  private async signup(f: FieldTree<SignupModel>): Promise<TreeValidationResult> {
    this.error.set(null);
    const { userName, email, password } = f().value(); // confirm은 보내지 않는다

    try {
      await firstValueFrom(this.auth.signup({ userName, email, password }));
    } catch (err) {
      const p = readProblem(err);
      if (p.status === 403) {
        this.open.set(false); // 화면을 연 뒤에 가입이 닫힘
        return undefined;
      }
      if (p.retryAfter) this.wait.start(p.retryAfter);
      this.error.set(p.message);
      const fields: Partial<Record<string, FieldTree<string>>> = {
        userName: f.userName,
        email: f.email,
        password: f.password,
      };
      // 칸 이름을 모르는 오류는 폼 위 알림으로
      const unknown = Object.entries(p.errors)
        .filter(([key]) => !fields[key])
        .flatMap(([, messages]) => messages);
      if (unknown.length) this.error.set(unknown[0]);
      return Object.entries(p.errors).flatMap(([key, messages]) => {
        const fieldTree = fields[key];
        return fieldTree ? messages.map((message) => ({ fieldTree, kind: 'server', message })) : [];
      });
    }

    // 주소가 아니라 이동 상태로 ─ 새로고침하면 사라지고 기록에 안 남는다
    await this.router.navigate(['/signup/sent'], { state: { userName, email } });
    return undefined;
  }
}
