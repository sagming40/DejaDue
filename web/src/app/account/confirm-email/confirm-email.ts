import { Component, type OnInit, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideCircleAlert } from '@ng-icons/lucide';
import { HlmAlertImports } from '@spartan-ng/helm/alert';
import { HlmButtonImports } from '@spartan-ng/helm/button';
import { firstValueFrom } from 'rxjs';
import { AuthService } from '../../api/auth/auth.service';
import { readProblem } from '../../core/auth/problem';
import { Session } from '../../core/auth/session';
import { AuthLayout } from '../auth-layout/auth-layout';

type State = 'checking' | 'done' | 'bad-link' | 'failed';

// 서버 BadLink()와 같은 문장 ─ 링크 값이 비어 서버에 묻지 않을 때도 쓴다
const BAD_LINK = '확인 링크가 올바르지 않거나 만료되었습니다.';

@Component({
  imports: [RouterLink, NgIcon, HlmAlertImports, HlmButtonImports, AuthLayout],
  providers: [provideIcons({ lucideCircleAlert })],
  selector: 'app-confirm-email',
  templateUrl: './confirm-email.html',
})
export class ConfirmEmail implements OnInit {
  private readonly auth = inject(AuthService);
  protected readonly session = inject(Session);

  // 메일 링크의 ?userId=…&code=… 가 바로 들어온다 (withComponentInputBinding)
  readonly userId = input<string>();
  readonly code = input<string>();

  protected readonly state = signal<State>('checking');
  protected readonly message = signal<string | null>(null);

  // input은 constructor 뒤에 들어온다 ─ ngOnInit에서 읽는다
  ngOnInit(): void {
    void this.session.load(); // 가드가 없는 주소라 로그인 여부를 여기서 묻는다 ─ [홈으로] / [로그인]
    void this.confirm();
  }

  // GET으로 바로 처리하지 않는다 ─ 메일 검사기가 링크를 먼저 열어도 확인되지 않게 (ARCHITECTURE 5장)
  protected async confirm(): Promise<void> {
    const userId = this.userId();
    const code = this.code();
    if (!userId || !code) {
      this.fail('bad-link', BAD_LINK);
      return;
    }

    this.state.set('checking');
    try {
      await firstValueFrom(this.auth.confirmEmail({ userId, code }));
      await this.session.load(); // 이미 부른 것을 기다릴 뿐 ─ [로그인]이 잠깐 보였다 [홈으로]로 바뀌지 않게
      this.state.set('done');
    } catch (err) {
      const p = readProblem(err);
      // 400 = 링크 문제 (칸 오류가 붙은 400은 title이 영어 기본 문장이라 우리 문장으로)
      if (p.status === 400) this.fail('bad-link', p.message ?? BAD_LINK);
      // 연결 안 됨 · 5xx · 429 ─ 링크는 멀쩡할 수 있다, 다시 시도
      else this.fail('failed', p.message);
    }
  }

  private fail(state: State, message: string | null): void {
    this.message.set(message);
    this.state.set(state);
  }
}
