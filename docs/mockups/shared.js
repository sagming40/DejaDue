// 거친 와이어 공용 스크립트 — 주소 파라미터로 상태를 바꿔 본다.
//   ?offline=1     오프라인 띠 + 쓰기 버튼 흐리게
//   ?state=empty   빈 상태(데이터 0건) · ?state=quiet 구독은 있는데 그 달 결제 0건(홈)
//   ?sheet=이름    시트 · 대화상자 열기 (data-sheet="이름")
//   ?memo=0        와이어 설명 메모 숨기기
// 큰 이동은 폰 아래쪽 탭 3개 · PC 위쪽 메뉴, 같은 항목(decisions/0008).
(function () {
  const p = new URLSearchParams(location.search);
  const b = document.body;
  if (p.get('offline') === '1') b.classList.add('is-offline');
  if (p.get('state') === 'empty') b.classList.add('is-empty');
  if (p.get('state') === 'quiet') b.classList.add('is-quiet');
  if (p.get('memo') === '0') b.classList.add('hide-memo');
  // 화면 안 상태 바꾸기(계정 화면들): data-st="이름 …"인 덩어리는 ?state가 그 이름일 때만 보인다. 없으면 "default"
  const st = p.get('state') || 'default';
  document.querySelectorAll('[data-st]').forEach(el => { el.hidden = !el.dataset.st.split(' ').includes(st); });
  const offline = '<div class="offline">오프라인이라 보기만 돼요 · 마지막 동기화 12월 16일 08:12</div>';
  const tabs = [['home', '홈', 'Home'], ['subs', '구독', 'Subscriptions'], ['set', '설정', 'Settings']];

  // 폰 화면: 오프라인 띠와 아래쪽 탭을 채운다
  const phone = document.querySelector('.phone');
  if (phone) {
    phone.insertAdjacentHTML('afterbegin', offline);
    const tab = phone.dataset.tab;
    if (tab) {
      phone.insertAdjacentHTML('beforeend', '<nav class="tabbar">' +
        tabs.map(([k, t, f]) => `<a href="${f}.mobile.html" class="${k === tab ? 'on' : ''}">${t}</a>`).join('') + '</nav>');
    }
  }

  // PC 화면: <header class="nav" data-tab="…">를 위쪽 메뉴로 채운다. 설정은 PC 와이어가 없어 폰 것을 연다
  const nav = document.querySelector('header.nav[data-tab]');
  if (nav) {
    const tab = nav.dataset.tab;
    nav.innerHTML = '<span class="logo">DejaDue</span>' +
      tabs.map(([k, t, f]) => `<a href="${f === 'Settings' ? '../mobile/Settings.mobile' : f + '.desktop'}.html" class="${k === tab ? 'on' : ''}">${t}</a>`).join('') +
      '<span class="spacer"></span><span class="kbd">Ctrl K</span>';
    nav.insertAdjacentHTML('afterend', offline);
  }

  // 시트 · 대화상자
  const s = p.get('sheet');
  if (s) {
    document.querySelectorAll(`[data-sheet="${s}"]`).forEach(el => el.classList.add('open'));
    if (!document.querySelector(`.toast[data-sheet="${s}"]`)) document.querySelectorAll('.scrim').forEach(el => el.classList.add('open')); // 알림은 화면을 가리지 않는다
  }
})();
