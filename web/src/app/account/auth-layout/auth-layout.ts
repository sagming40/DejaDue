import { Component } from '@angular/core';

type Tone = 'near' | 'mid' | 'far' | 'missed';

// 예시 FEED 한 줄 ─ 지어낸 값
interface DemoRow {
  day: number;
  left: string;
  name: string;
  cat: string;
  amount: string;
  tone: Tone;
}

const ROWS: DemoRow[] = [
  {
    day: 20,
    left: 'D-4',
    name: '클라우드 200GB',
    cat: '저장공간',
    amount: '3,300원',
    tone: 'near',
  },
  { day: 24, left: 'D-8', name: '사진보관함', cat: '저장공간', amount: '32,630원', tone: 'mid' },
  { day: 31, left: 'D-15', name: '코드도우미 AI', cat: '업무', amount: '$20.00', tone: 'far' },
  {
    day: 10,
    left: '확인 필요',
    name: '온라인 강의 패스',
    cat: '교육',
    amount: '89,000원',
    tone: 'missed',
  },
];

@Component({
  selector: 'app-auth-layout',
  templateUrl: './auth-layout.html',
})
export class AuthLayout {
  protected readonly rows = ROWS;

  // 결제일이 가까울수록 MINT가 진하다, 놓친 것은 호박색
  protected readonly border: Record<Tone, string> = {
    near: 'border-primary/60',
    mid: 'border-primary/35',
    far: 'border-border',
    missed: 'border-missed',
  };
  protected readonly day: Record<Tone, string> = {
    near: 'text-primary',
    mid: 'text-primary/70',
    far: 'text-muted-foreground',
    missed: 'text-missed',
  };
  protected readonly dot: Record<Tone, string> = {
    near: 'bg-primary ring-6 ring-primary/20',
    mid: 'bg-primary/60 ring-4 ring-primary/15',
    far: 'bg-primary/30',
    missed: 'bg-missed',
  };
}
