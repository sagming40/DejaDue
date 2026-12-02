// 디자인 시안용 홈 화면 — 같은 내용(month.js)을 그리고 방향은 styled.css가 입힌다.
//   ?style=receipt | almanac | orbit | sticker | poster | notebook   방향 (기본 receipt)
//   ?dark=1                            어두운 테마
// <body data-device="phone | desk">에 따라 폰(아래쪽 탭) · PC(위쪽 메뉴 + 보조 칸)를 그린다.
(function () {
  const q = new URLSearchParams(location.search), b = document.body, M = MONTH;
  b.dataset.style = q.get('style') || 'receipt';
  if (q.get('dark') === '1') b.dataset.dark = '1';
  if (q.get('day')) b.dataset.day = q.get('day');             // ?day=serif | bold — 궤도에 큰 날짜 칸(G안)
  if (q.get('accent')) b.dataset.accent = q.get('accent');   // ?accent=mint | violet — 포인트 색만 바꾼다
  const desk = b.dataset.device === 'desk';
  const won = n => `<span class="num">${n.toLocaleString('ko-KR')}</span>원`;

  // 카테고리 → 색 번호(딱지 시안이 쓴다)
  const CAT = { '영상 · 음악': 1, '뉴스': 2, '교육': 3, '저장공간': 4, '업무': 5 };
  let nowDone = false, rows = '';
  M.pays.forEach(p => {
    if (!nowDone && p.d > M.today) { rows += `<div class="now">오늘 · 12월 ${M.today}일 ${M.dow[M.dowOf(M.today)]}요일</div>`; nowDone = true; }
    const dow = M.dowOf(p.d), wk = dow === 0 ? 'sun' : dow === 6 ? 'sat' : '';
    const tag = p.state === 'paid' ? '<em class="tag">냈음</em>' : p.state === 'wait' ? '<em class="tag">확인 필요</em>' : '';
    const meta = p.state === 'left' ? `D-${p.d - M.today} · ${p.cat}${p.fx ? ' · ' + p.fx : ''}` : p.cat;
    // 폰은 이름이 잘리지 않게 상태 딱지를 아랫줄로 내린다
    const acts = p.state === 'wait' ? '<div class="acts"><button class="btn">건너뜀</button><button class="btn pri">냈음</button></div>' : '';
    // 다가올수록 밝게(궤도 시안) — 오늘에서 15일 안쪽을 1 → 0.25로
    const near = p.state === 'left' ? Math.max(.25, 1 - (p.d - M.today) / 20).toFixed(2) : 0;
    rows += `<article class="row s-${p.state} ${wk}" data-cat="${CAT[p.cat] || 5}" style="--near:${near}">
      <div class="day"><b>${p.d}</b><span>${M.dow[dow]}</span></div>
      <div class="ent"><div class="top"><span class="name">${p.name}</span>${desk ? tag : ""}<i class="lead"></i><span class="amt">${p.amt}</span></div>
        <div class="meta">${desk ? "" : tag + " "}${meta}</div>${acts}</div></article>`;
  });

  const sum = {}; M.pays.forEach(p => sum[p.cat] = (sum[p.cat] || 0) + p.krw);
  const cats = Object.entries(sum).sort((a, c) => c[1] - a[1]);
  const carry = `<div class="sec"><span>11월에서 넘어온 것</span></div>
    <div class="box carry"><div class="grow"><div style="font-weight:600">코드도우미 AI</div><div class="meta">11월 30일 · <span class="num">$20.00</span></div></div><button class="btn">확인</button></div>`;
  const catBox = `<div class="sec"><span>카테고리</span><span>12월 예정 기준</span></div>
    <div class="box"><div class="catbar">${cats.map(([, v]) => `<i style="width:${v / M.total * 100}%"></i>`).join('')}</div>
    ${cats.map(([c, v]) => `<div class="cat"><span>${c}</span><span class="num">${Math.round(v / M.total * 100)}%</span></div>`).join('')}</div>`;
  const sumBox = `<section class="sum"><div class="label">12월 예정</div>
    <div class="total num">${M.total.toLocaleString('ko-KR')}<small>원</small></div>
    <p class="line"><b>${won(M.paid)}</b> 냈고 <b>${won(M.left)}</b> 남았어요</p>
    <p class="need">확인 필요 ${won(M.wait)}</p></section>`;

  const menu = [['홈', 1], ['구독', 0], ['설정', 0]];
  document.getElementById('app').outerHTML = desk
    ? `<div class="app desk">
        <header class="bar"><span class="logo">DejaDue</span><nav class="menu">${menu.map(([t, on]) => `<a class="${on ? 'on' : ''}">${t}</a>`).join('')}</nav><span class="spacer"></span><span class="kbd">Ctrl K</span></header>
        <div class="body"><main class="col"><div class="month"><i>‹</i>2026년 12월<i>›</i></div>${sumBox}<section class="feed">${rows}</section></main>
          <aside class="aux">${carry}${catBox}<div class="meta" style="margin-top:10px">환율 12월 16일 기준</div></aside></div></div>`
    : `<div class="app phone">
        <header class="bar"><span class="mon"><i>‹</i>12월<i>›</i></span><span class="spacer"></span><span class="fx">환율 12/16 기준</span></header>
        <div class="body"><main class="col">${sumBox}
          <div class="box fold"><span>카테고리별</span><span>교육 48% · 저장공간 19% … ⌄</span></div>
          ${carry}<section class="feed">${rows}</section></main></div>
        <nav class="tabs">${menu.map(([t, on]) => `<a class="${on ? 'on' : ''}">${t}</a>`).join('')}</nav></div>`;
})();
