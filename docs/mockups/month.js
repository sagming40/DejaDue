// 한 달 배치 비교(B2 · D · E · F)가 같이 쓰는 지어낸 12월 데이터.
// "오늘"은 12월 16일 — 냈음 · 확인 필요 · 남음이 다 보이게 잡았다.
window.MONTH = {
  year: 2026, month: 12, days: 31, today: 16,
  firstDow: 2, // 2026-12-01은 화요일(0 = 일)
  total: 186350, paid: 32300, wait: 89000, left: 65050,
  // state: paid 냈음 · wait 확인 필요 · left 남음
  pays: [
    { d: 1, name: '스트림플러스', amt: '13,500원', krw: 13500, state: 'paid', cat: '영상 · 음악' },
    { d: 5, name: '뮤직박스', amt: '10,900원', krw: 10900, state: 'paid', cat: '영상 · 음악' },
    { d: 7, name: '뉴스레터 프로', amt: '7,900원', krw: 7900, state: 'paid', cat: '뉴스' },
    { d: 10, name: '온라인 강의 패스', amt: '89,000원', krw: 89000, state: 'wait', cat: '교육' },
    { d: 20, name: '클라우드 200GB', amt: '3,300원', krw: 3300, state: 'left', cat: '저장공간' },
    { d: 24, name: '사진보관함', amt: '32,630원', krw: 32630, state: 'left', cat: '저장공간' },
    { d: 31, name: '코드도우미 AI', amt: '$20.00', krw: 29120, state: 'left', cat: '업무', fx: '≈ 29,120원' },
  ],
  dow: ['일', '월', '화', '수', '목', '금', '토'],
};
MONTH.dowOf = d => (MONTH.firstDow + d - 1) % 7;
MONTH.fmt = n => n.toLocaleString('ko-KR') + '원';
