/* 로그인 · 가입 디자인 시안. 주소 파라미터:
   ?v=A(지금 구현) | B(밤하늘 날짜) | C(두 칸 · 다가오는 결제)
   ?screen=login | signup
   ?state= login: failed · unconfirmed · sending · empty / signup: mismatch · sent
   ?light=1 밝게, ?memo=0 메모 숨김. 값은 DESIGN 4장 G1, 예시 데이터는 지어낸 것(month.js와 같은 이름). */
(() => {
  const q = new URLSearchParams(location.search);
  const v = q.get('v') || 'A';
  const screen = q.get('screen') || 'login';
  const state = q.get('state') || '';
  const phone = document.body.dataset.device === 'phone';
  document.documentElement.dataset.light = q.get('light') || '0';
  document.documentElement.dataset.memo = q.get('memo') || '1';

  const eye = '<span class="eye" aria-hidden="true">👁</span>';
  const input = (value, { ph = false, bad = false, pw = false } = {}) =>
    `<div class="input${ph ? ' ph' : ''}${bad ? ' bad' : ''}">${value}${pw ? eye : ''}</div>`;

  // ── 알림 (DESIGN 3장 문구)
  function alerts() {
    if (screen !== 'login') return '';
    if (state === 'failed')
      return `<div class="alert bad"><span class="ic"></span><b>ID 또는 비밀번호가 올바르지 않습니다.</b></div>`;
    if (state === 'unconfirmed')
      return `<div class="alert"><span class="ic"></span><b>메일 확인이 필요합니다.</b>
        <span>받은 편지함의 링크를 눌러 주세요.</span>
        <span class="act"><button class="btn outline">확인 메일 다시 보내기</button></span></div>`;
    return '';
  }

  // ── 로그인 폼
  function loginForm({ note }) {
    const empty = state === 'empty';
    const sending = state === 'sending';
    return `
      <div class="field"><label>ID</label>${empty ? input('', { bad: true }) : input('sagmin')}
        ${empty ? '<div class="err">ID를 입력해 주세요.</div>' : ''}</div>
      <div class="field"><label>비밀번호</label>${empty ? input('', { bad: true, pw: true }) : input('••••••••••••••••', { pw: true })}
        ${empty ? '<div class="err">비밀번호를 입력해 주세요.</div>' : ''}</div>
      <div class="keep"><span class="sw"></span>이 기기에서 로그인 유지</div>
      ${note ? '<div class="keep-note">공용 기기에서는 꺼 주세요.</div>' : ''}
      <button class="btn primary"${sending ? ' disabled' : ''}>${sending ? '<span class="spin"></span>로그인하는 중…' : '로그인'}</button>`;
  }
  const loginLinks = `<nav class="links"><a>ID 찾기</a><span>|</span><a>비밀번호 찾기</a><span>|</span><a>가입하기</a></nav>`;

  // ── 가입 폼 · 보냄 화면
  function signupForm() {
    const mm = state === 'mismatch';
    return `
      <div class="field"><label>ID</label>${input('sagmin')}<div class="help">영문 소문자 · 숫자 4 ~ 20자, 나중에 변경할 수 없습니다</div></div>
      <div class="field"><label>메일</label>${input('me@example.com')}<div class="help">확인 메일과 ID · 비밀번호 찾기에 사용합니다</div></div>
      <div class="field"><label>비밀번호</label>${input('••••••••••••••••', { pw: true })}<div class="help">15자 이상, 기호 1자 이상</div></div>
      <div class="field"><label>비밀번호 확인</label>${input('••••••••••••••••', { pw: true, bad: mm })}
        ${mm ? '<div class="err">비밀번호가 일치하지 않습니다.</div>' : ''}</div>
      <button class="btn primary">가입하고 확인 메일 받기</button>`;
  }
  const signupLinks = `<nav class="links one"><span>계정이 있으면</span><a><b>로그인</b></a></nav>`;
  const sent = `
    <div class="done">
      <div class="mark"></div>
      <h2>확인 메일을 보냈습니다</h2>
      <p>me@example.com 받은 편지함의 링크를 눌러 주세요.<br>메일이 보이지 않으면 스팸함도 확인해 주세요.</p>
      <button class="btn outline">다시 보내기</button>
    </div>`;

  // 화면 본문 — 카드 안
  function body({ note, title }) {
    if (screen === 'signup' && state === 'sent') return `<div class="card">${sent}</div>`;
    const head = title ? `<div class="title">${title}</div>` : '';
    if (screen === 'signup') return `${head}<div class="card">${signupForm()}</div>${signupLinks}`;
    return `${head}${alerts()}<div class="card">${loginForm({ note })}</div>${loginLinks}`;
  }

  // ── B 바탕: 명조 날짜 숫자. [날, x%, y%, 크기px, 종류(near·miss), 빛]
  const STARS = [
    [3, 8, 6, 34], [7, 46, 2, 40], [10, 88, 30, 40, 'miss'], [12, 4, 34, 28], [14, 62, 14, 24],
    [16, 16, 62, 38], [18, 74, 1, 84, 'near', .95], [20, 6, 84, 64, 'near', .65], [22, 46, 92, 28],
    [24, 70, 82, 52, 'near', .4], [26, 30, 4, 22], [28, 92, 90, 30], [31, 38, 74, 26, 'near', .25], [5, 52, 46, 20], [9, 24, 22, 24],
  ];
  const sky = () => `<div class="sky" aria-hidden="true">${STARS.map(([d, x, y, s, k, g]) =>
    `<span class="${k || ''}" style="left:${x}%;top:${y}%;font-size:${phone ? Math.round(s * .7) : s}px;${g ? `--glow:${g}` : ''}">${d}</span>`).join('')}</div>`;

  // ── C 피드 모형 — 오늘은 12월 16일(month.js)
  const ROWS = [
    { d: 20, dl: 'D-4', name: '클라우드 200GB', cat: '저장공간', amt: '3,300원', near: .9 },
    { d: 24, dl: 'D-8', name: '사진보관함', cat: '저장공간', amt: '32,630원', near: .55 },
    { d: 31, dl: 'D-15', name: '코드도우미 AI', cat: '업무', amt: '$20.00', near: .25 },
    { d: 10, dl: '확인 필요', name: '온라인 강의 패스', cat: '교육', amt: '89,000원', miss: true },
  ];
  const mini = n => `<div class="mini" aria-hidden="true">${ROWS.slice(0, n).map(r =>
    `<div class="mrow${r.miss ? ' miss' : ''}" style="--near:${r.near || 1}">
      <div class="d"><b class="num">${r.d}</b><small>${r.dl}</small></div>
      <div class="nm">${r.name}<small>${r.cat}</small></div><div class="amt">${r.amt}</div></div>`).join('')}</div>`;

  const MEMO = {
    A: 'A · 지금 구현 그대로 — 가운데 카드, 민트 네모 + 고딕 로고. DESIGN 4장은 로고를 명조로 정해 두었는데 구현에서 빠졌다.',
    B: 'B · 밤하늘 날짜 — 바탕에 명조 날짜 숫자를 흩뿌리고, 가까운 날(18 · 20 · 24 · 31)만 민트로 빛난다. 호박색 10은 놓친 날. 홈 방향 문장("돌아오는 날짜가 밤하늘에 크게 떠 있고")을 그대로 바탕으로. 폼은 카드에 둔다(밝게 입력칸 테두리 대비 — DESIGN 4장). 숫자는 장식이라 화면 읽기 프로그램에는 숨긴다.',
    C: 'C · 두 칸 — PC 왼쪽에 "다가오는 결제" 피드 모형(홈 궤도 줄과 같은 모양, 지어낸 예시), 오른쪽 폼. 폰은 위에 로고 + 피드 두 줄. 로그인 화면에서 앱이 무엇을 하는지 바로 보인다(cbt-journal · Itinerail 방식).',
  };
  const NOTE = '문구 후보: "공용 기기에서는 꺼 주세요."(로그인 유지 아래, B · C에만) · "로그인하는 중…"(?state=sending) · 가입 아래 "계정이 있으면 로그인" · C 왼쪽 문장.';

  let html;
  if (v === 'C' && !phone) {
    html = `<div class="split v-C">
      <aside class="pane">
        <div class="logo"><i></i>DejaDue</div>
        <div class="say"><p>돌아오는 결제일을<br>먼저 알려 드립니다</p>
          <small>잊고 있던 내 구독, 스마트하게 관리하자</small></div>
        ${mini(4)}
      </aside>
      <div class="col">${body({ note: true, title: screen === 'signup' ? (state === 'sent' ? '' : '가입하기') : '로그인' })}</div>
    </div>`;
  } else if (v === 'C') {
    html = `<div class="v-C"><div class="strip"><div class="logo"><i></i>DejaDue</div>${screen === 'signup' && state === 'sent' ? '' : mini(2)}</div>
      <div class="col">${body({ note: true, title: screen === 'signup' ? (state === 'sent' ? '' : '가입하기') : '' })}</div></div>`;
  } else {
    const serif = v === 'B';
    const brand = `<header class="brand">${serif ? '' : '<div class="mark"></div>'}
      <h1 class="${serif ? 'serif' : ''}" style="${serif ? 'font-size:36px' : ''}">DejaDue</h1>
      <p class="sub">잊고 있던 내 구독, 스마트하게 관리하자</p></header>`;
    html = `${v === 'B' ? sky() : ''}<div class="col">${brand}${body({ note: v === 'B', title: screen === 'signup' && state !== 'sent' ? '가입하기' : '' })}</div>`;
  }
  document.getElementById('app').innerHTML =
    `<div class="frame">${html}<div class="memo">${MEMO[v] || ''}<br>${NOTE}</div></div>`;
})();
