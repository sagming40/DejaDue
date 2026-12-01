# 개발 일지

> 겪은 일 · 막힌 일 · 그때 배운 것을 적는다. **최신이 위.**
> 진행 상황은 [PLAN.md](PLAN.md), 결정의 이유는 [decisions/](decisions/README.md).

## 현재 상태
| 항목 | 내용 |
|---|---|
| 단계 | M1 · 설계 (M0 ✅ 2026-12-01) |
| 진행 중 | 거친 와이어 사용자 검토 ([mockups/Flow.html](mockups/Flow.html)) |
| 다음에 할 일 | 와이어 검토 반영(달력 F-22 · 탭 4개 확인 포함) → DATA_MODEL |
| 기기별로 할 일 | 노트북 — .NET 11 SDK 설치(지금 9.0.313뿐, 사용자가 직접). Angular CLI는 코드 시작할 때 |

---

## 2026-12-01 (7) · M0 닫기 · 저장소 설명 (노트북)

### 한 일
- 사용자가 M0 닫기 점검 결과(archive [DEVLOG_M0.md](archive/DEVLOG_M0.md) (6))를 보고 닫으라고 했다 → PLAN M0 ✅ 2026-12-01, 날짜 블록 (1) ~ (6)을 `archive/DEVLOG_M0.md`로 옮기고 상대 링크를 `../`로 맞췄다(문서 상대 링크 검사 깨짐 0건).
- GitHub 저장소 설명을 "구독 서비스 관리 데스크톱 앱" → "폰 · PC에서 쓰는 구독 결제 관리 웹앱(PWA) — ASP.NET Core + Angular"로 고쳤다(사용자 확인 뒤 `gh repo edit`, `gh repo view`로 다시 읽어 바뀐 값 확인).
- 이 세션에서 stack-research 저장소에도 이번에 확인한 것(ASP.NET Core · Angular 부품 줄, .NET 10 · 11 지원 종료일이 같다는 것, `@angular/aria`)을 돌려 넣었다 — 그 저장소 `1014a53`.

### 이번 세션 커밋
- `a3c6341` M0 ✅ · archive

### 다음에 할 일
- "현재 상태" 그대로 — M1 화면 흐름 · 와이어부터.

---

## M0 · 요구사항 · 스택 고르기 (2026-12-01) — [archive/DEVLOG_M0.md](archive/DEVLOG_M0.md)

옛 SubLog를 서버 + DB + PWA로 다시 설계하기로 하고(0001), 스택을 ASP.NET Core(.NET 11) · Angular 22 · PostgreSQL 18 · GitHub Actions로 정했다(0002 ~ 0007). 외부 데이터 조건을 공식 페이지로 확인했고, 닫기 점검에서 S 기능 단계(M6)를 더했다.
