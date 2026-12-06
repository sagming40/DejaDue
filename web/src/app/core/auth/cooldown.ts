import { DestroyRef, computed, inject, signal } from '@angular/core';

// MAIL 보내는 BUTTON · 429 뒤 BUTTON을 n초 막는다 ─ COMPONENT 안(field 초기화)에서 만든다
export function cooldown() {
  const left = signal(0);
  let timer: ReturnType<typeof setInterval> | undefined;

  const stop = () => {
    clearInterval(timer);
    timer = undefined;
  };
  inject(DestroyRef).onDestroy(stop); // 화면을 떠나면 TIMER도 끈다

  function start(seconds: number): void {
    stop();
    const until = Date.now() + seconds * 1000; // 끝나는 시각 기준 ─ TAB이 잠들어도 맞는다
    const tick = () => {
      const s = Math.max(0, Math.ceil((until - Date.now()) / 1000));
      left.set(s);
      if (s === 0) stop();
    };
    tick();
    timer = setInterval(tick, 250);
  }

  return {
    left: left.asReadonly(), // 남은 초(sec) ─ BUTTON 글자에
    active: computed(() => left() > 0), // BUTTON [disabled]에
    start,
  };
}
