# 개발 일지

> 겪은 일 · 막힌 일 · 그때 배운 것을 적는다. **최신이 위.**
> 진행 상황은 [PLAN.md](PLAN.md), 결정의 이유는 [decisions/](decisions/README.md).

## 현재 상태
| 항목 | 내용 |
|---|---|
| 단계 | M1 · 설계 (M0 ✅ 2026-12-01) |
| 진행 중 | 없음 — M1 시작 전 |
| 다음에 할 일 | M1 첫 작업: 화면 목록 · 화면 사이 이동 · 거친 목업(와이어) → REQUIREMENTS 빈 곳 고치기. 그다음 DATA_MODEL |
| 기기별로 할 일 | 노트북 — .NET 11 SDK 설치(지금 9.0.313뿐, 사용자가 직접). Angular CLI는 코드 시작할 때 |

---

## M0 · 요구사항 · 스택 고르기 (2026-12-01) — [archive/DEVLOG_M0.md](archive/DEVLOG_M0.md)

옛 SubLog를 서버 + DB + PWA로 다시 설계하기로 하고(0001), 스택을 ASP.NET Core(.NET 11) · Angular 22 · PostgreSQL 18 · GitHub Actions로 정했다(0002 ~ 0007). 외부 데이터 조건을 공식 페이지로 확인했고, 닫기 점검에서 S 기능 단계(M6)를 더했다.
