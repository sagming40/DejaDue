// 거친 와이어 공용 스크립트 — 주소 파라미터로 상태를 바꿔 본다.
//   ?offline=1     오프라인 띠 + 쓰기 버튼 흐리게
//   ?state=empty   빈 상태(데이터 0건)
//   ?sheet=이름    시트 · 대화상자 열기 (data-sheet="이름")
//   ?memo=0        와이어 설명 메모 숨기기
(function () {
  const p = new URLSearchParams(location.search);
  const b = document.body;
  if (p.get('offline') === '1') b.classList.add('is-offline');
  if (p.get('state') === 'empty') b.classList.add('is-empty');
  if (p.get('memo') === '0') b.classList.add('hide-memo');

  // 폰 화면: 오프라인 띠와 아래쪽 탭을 채운다
  const phone = document.querySelector('.phone');
  if (phone) {
    phone.insertAdjacentHTML('afterbegin', '<div class="offline">오프라인이라 보기만 돼요 · 마지막 동기화 12월 1일 08:12</div>');
    const tab = phone.dataset.tab;
    if (tab) {
      // data-tabs="3" — 채택한 탭 3개(decisions/0008). 없으면 옛 탭 4개 그대로
      const tabs = phone.dataset.tabs === '3'
        ? [['home', '홈', 'HomeE'], ['subs', '구독', 'Subscriptions'], ['set', '설정', 'Settings']]
        : [['home', '홈', 'Home'], ['pay', '결제', 'Payments'], ['subs', '구독', 'Subscriptions'], ['set', '설정', 'Settings']];
      phone.insertAdjacentHTML('beforeend', '<nav class="tabbar">' +
        tabs.map(([k, t, f]) => `<a href="${f}.mobile.html${location.search}" class="${k === tab ? 'on' : ''}">${t}</a>`).join('') + '</nav>');
    }
  }

  // PC 화면: 사이드바
  const desk = document.querySelector('.desk');
  if (desk) {
    const tab = desk.dataset.tab;
    const tabs = [['home', '홈', 'Home'], ['pay', '결제', 'Payments'], ['subs', '구독', 'Subscriptions'], ['set', '설정', 'Settings']];
    desk.insertAdjacentHTML('afterbegin', '<aside class="side"><div class="logo">DejaDue</div>' +
      tabs.map(([k, t, f]) => `<a href="${f === 'Settings' ? '../mobile/Settings.mobile' : f + '.desktop'}.html" class="${k === tab ? 'on' : ''}">${t}</a>`).join('') +
      '<div class="offline" style="margin-top:16px;border-radius:6px">오프라인 · 보기만</div></aside>');
  }

  // 시트 · 대화상자
  const s = p.get('sheet');
  if (s) {
    document.querySelectorAll(`[data-sheet="${s}"]`).forEach(el => el.classList.add('open'));
    document.querySelectorAll('.scrim').forEach(el => el.classList.add('open'));
  }
})();
