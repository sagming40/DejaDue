import { Component, computed, inject, input, signal } from '@angular/core';
import {
  type FieldTree,
  FormField,
  FormRoot,
  type TreeValidationResult,
  email,
  form,
  required,
} from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideCircleAlert } from '@ng-icons/lucide';
import { HlmAlertImports } from '@spartan-ng/helm/alert';
import { HlmButtonImports } from '@spartan-ng/helm/button';
import { HlmFieldImports } from '@spartan-ng/helm/field';
import { HlmInputImports } from '@spartan-ng/helm/input';
import { firstValueFrom } from 'rxjs';
import { AuthService } from '../../api/auth/auth.service';
import type { RecoveryRequest } from '../../api/model';
import { cooldown } from '../../core/auth/cooldown';
import { readProblem } from '../../core/auth/problem';
import { AuthLayout } from '../auth-layout/auth-layout';

export type RecoveryKind = 'id' | 'password';

// 두 화면은 문구와 부르는 API만 다르다
const TEXT = {
  id: {
    title: 'ID 찾기',
    lead: '가입한 메일을 입력하면 그 메일로 ID를 보내 드립니다.',
    button: 'ID 받기',
    arrive: '가입한 메일이면 ID가 도착합니다.',
    other: { label: '비밀번호 찾기', link: '/forgot-password' },
  },
  password: {
    title: '비밀번호 찾기',
    lead: '가입한 메일을 입력하면 새 비밀번호를 정하는 링크를 보내 드립니다. ID는 몰라도 됩니다.',
    button: '링크 받기',
    arrive: '가입한 메일이면 재설정 링크가 도착합니다.',
    other: { label: 'ID 찾기', link: '/find-id' },
  },
} as const;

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
  providers: [provideIcons({ lucideCircleAlert })],
  selector: 'app-recovery-mail',
  templateUrl: './recovery-mail.html',
})
export class RecoveryMail {
  private readonly auth = inject(AuthService);

  readonly kind = input.required<RecoveryKind>();
  protected readonly text = computed(() => TEXT[this.kind()]);

  protected readonly sentTo = signal<string | null>(null); // 보낸 주소 ─ 있으면 "보냈습니다" 화면
  protected readonly resent = signal(false);
  protected readonly error = signal<string | null>(null);
  private readonly mailWait = cooldown(); // 보낸 주소로 60초 (서버가 주소마다 1분에 한 통, 0018)
  private readonly limitWait = cooldown(); // 429 Retry-After ─ 어느 주소든 막는다
  private readonly lastSent = signal<string | null>(null);

  private readonly model = signal<RecoveryRequest>({ email: '' });
  protected readonly mailForm = form(
    this.model,
    (p) => {
      // 서버 RecoveryRequest와 같은 문장
      required(p.email, { message: '이메일 주소를 입력해 주세요.' });
      email(p.email, { message: '이메일 형식이 올바르지 않습니다.' });
    },
    { submission: { action: (f) => this.submit(f) } },
  );

  // 남은 초 ─ 주소를 고쳐 쓰면 60초는 풀린다 (다른 주소라 서버가 보낸다)
  protected readonly waitLeft = computed(() => {
    const same = this.model().email === this.lastSent();
    return Math.max(this.limitWait.left(), same ? this.mailWait.left() : 0);
  });

  protected errorOf(field: FieldTree<string>): string | null {
    const s = field();
    return s.touched() && s.invalid() ? (s.errors()[0]?.message ?? null) : null;
  }

  // 계정이 있든 없든 서버는 202 ─ 화면도 늘 "보냈습니다" (가입 여부가 새지 않게)
  private send(address: string): Promise<unknown> {
    const req = { email: address };
    return firstValueFrom(
      this.kind() === 'id' ? this.auth.findId(req) : this.auth.forgotPassword(req),
    );
  }

  private async submit(f: FieldTree<RecoveryRequest>): Promise<TreeValidationResult> {
    this.error.set(null);
    const address = f.email().value();
    try {
      await this.send(address);
    } catch (err) {
      const p = readProblem(err);
      if (p.retryAfter) this.limitWait.start(p.retryAfter);
      this.error.set(p.message);
      return (p.errors['email'] ?? []).map((message) => ({
        fieldTree: f.email,
        kind: 'server',
        message,
      }));
    }
    this.sentTo.set(address);
    this.resent.set(false);
    this.markSent(address);
    return undefined;
  }

  protected async resend(): Promise<void> {
    const address = this.sentTo();
    if (!address) return;
    this.error.set(null);
    this.resent.set(false); // 지난번 성공 문장이 오류와 같이 남지 않게
    try {
      await this.send(address);
      this.resent.set(true);
      this.markSent(address);
    } catch (err) {
      const p = readProblem(err);
      this.error.set(p.message);
      if (p.retryAfter) this.limitWait.start(p.retryAfter);
    }
  }

  private markSent(address: string): void {
    this.lastSent.set(address);
    this.mailWait.start(60);
  }

  // 주소를 잘못 쳤을 때 ─ 칸에 그 주소를 남긴 채 폼으로
  protected editAddress(): void {
    this.sentTo.set(null);
    this.resent.set(false);
    this.error.set(null);
  }
}
