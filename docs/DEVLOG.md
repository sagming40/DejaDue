# 개발 일지

> 겪은 일 · 막힌 일 · 그때 배운 것을 적는다. **최신이 위.**
> 진행 상황은 [PLAN.md](PLAN.md), 결정의 이유는 [decisions/](decisions/README.md).

## 현재 상태
| 항목 | 내용 |
|---|---|
| 단계 | M2 · 뼈대 + 계정 (M1 ✅ 2026-12-02) |
| 진행 중 | M2 — 설계 · 순서 확정(PLAN M2, decisions/0014), 2단계 `server/` 끝, 3단계 EF Core + Identity 표 · 첫 마이그레이션 차례 |
| 다음에 할 일 | EF Core + Identity · 첫 마이그레이션 → 테스트 틀 · `ng new`(타이핑 학습 모드) → Identity 아이디 로그인 · 가입 · 찾기 · 탈퇴, Mailpit |
| 기기별로 할 일 | 노트북 — .NET 11 SDK 설치(사용자가 직접, M2 전에). 회사 PC는 11.0.100 설치함(2026-12-02) |

---

## M1 · 설계 (2026-12-01 ~ 12-02) — [archive/DEVLOG_M1.md](archive/DEVLOG_M1.md)

화면 13개와 와이어로 요구사항 빈 곳을 메웠다. 홈은 한 달 세로 피드(0008)이고, PC는 왼쪽 날짜 자를 둔다(0011). DATA_MODEL · ARCHITECTURE를 확정하고, 디자인 방향은 G1 "밤하늘의 일력"(0009), 화면 재료는 Spartan + 브라우저 기본 움직임(0010)으로 정했다. 계정은 아이디 로그인 · 가입 · 찾기 · 탈퇴를 정석대로 하기로 하고(0012 · 0013) 단계를 M7까지 나눴다.

---

## M0 · 요구사항 · 스택 고르기 (2026-12-01) — [archive/DEVLOG_M0.md](archive/DEVLOG_M0.md)

옛 SubLog를 서버 + DB + PWA로 다시 설계하기로 하고(0001), 스택을 ASP.NET Core(.NET 11) · Angular 22 · PostgreSQL 18 · GitHub Actions로 정했다(0002 ~ 0007). 외부 데이터 조건을 공식 페이지로 확인했고, 닫기 점검에서 S 기능 단계(M6)를 더했다.
