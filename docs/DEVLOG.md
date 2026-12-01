# 개발 일지

> 겪은 일 · 막힌 일 · 그때 배운 것을 적는다. **최신이 위.**
> 진행 상황은 [PLAN.md](PLAN.md), 결정의 이유는 [decisions/](decisions/README.md).

## 현재 상태
| 항목 | 내용 |
|---|---|
| 단계 | M0 · 요구사항 · 스택 고르기 |
| 진행 중 | 요구사항 확정 · 서버 ASP.NET Core(.NET 11) 확정(2026-12-01). 프론트 · 화면 재료 · 예약 작업 · 웹 푸시 · 메일은 아직 |
| 다음에 할 일 | 나머지 칸 고르기 → 외부 데이터(환율 · 웹 푸시 · 메일) 공식 조건 확인 |
| 기기별로 할 일 | 노트북 — .NET 11 SDK 설치(지금 9.0.313뿐, 사용자가 직접) |

---

## 2026-12-01 (2) · 서버 스택 확정 (노트북)

### 한 일
- stack-research 웹 층(major · mid · compare)에서 서버 후보를 ASP.NET Core · Go · Spring Boot 셋으로 추렸고, 사용자가 **ASP.NET Core**, 버전은 **.NET 11**을 골랐다 → [decisions/0002](decisions/0002-server-aspnet-core.md).
- REQUIREMENTS에 F-21(설치 패키지 — Android APK · AAB, Windows MSIX, S)을 넣었다. SubLog 때 못 만들어 본 설치 파일을 겪어 보려는 사용자 요청.
- 화면 재료는 shadcn/ui 바탕 + Magic UI를 잠정 후보로 두었다. Aceternity UI는 로그인 · 빈 화면 같은 연출 자리에만. **확정은 M1에서 DESIGN 방향과 시안을 본 뒤**에 한다(전역 "디자인 방향을 도구보다 먼저"). 사용자가 Aceternity UI Pro API 키를 받아 두었다 — 값은 Bitwarden에만 둔다.

### [설계]
- .NET 10 LTS와 11 STS의 지원 종료일이 둘 다 2028-11-14라서(공식 `releases-index.json`, 2026-12-01) 새 기능이 있는 11로 갔다. stack-research에 적힌 "해마다 안 올리려면 LTS"는 이번에는 차이가 없었다.

### 이번 세션 커밋
- `2ada769` F-21
- 이 블록과 같은 커밋(0002)

### 다음에 할 일
- 나머지 칸(프론트 · 예약 작업 · 웹 푸시 · 메일 · 인증 방식) 고르기.

## 2026-12-01 (1) · 요구사항 다시 정하고 문서 세트 시작 (노트북)

### 한 일
- 옛 [SubLog](https://github.com/sagming40/SubLog)(WPF · EF Core · SQLite)의 README · 작업 문서 · 모델 · 계산 · 환율 코드를 읽고 고칠 점을 뽑았다 → [REQUIREMENTS.md](REQUIREMENTS.md) 3장.
- 사용자와 요구사항을 다시 정했다: 내가 쓸 앱, 폰(Android) + PC, 웹 푸시 + 메일 알림(앱 상태와 상관없이), 실제로 낸 금액까지, 지금은 혼자 · 다중 사용자는 확장, 오프라인은 보기만.
- 그 답으로 로컬 데스크톱 앱이 아니라 서버 + DB + PWA로 가기로 했다 → [decisions/0001](decisions/0001-web-server-pwa.md).
- 이름을 정했다: SubLog(Subscription + log) 계보의 Subtotal과 말장난 쪽 후보를 놓고 사용자가 **DejaDue**를 골랐다. 사용자가 GitHub 공개 저장소 `sagming40/DejaDue`를 만들고 `C:\_dev\DejaDue`에 `git init -b main` · 원격 연결까지 했다.
- `docs/`를 세웠다: PLAN · DEVLOG · REQUIREMENTS · decisions/0001. 이어서 `.gitattributes`(사용자 요청) · `.editorconfig`를 넣었다.

### [설계]
- 핵심 데이터는 "구독 → 가격 이력 → 결제 회차(예정 · 냈음 · 건너뜀)" 세 단계로 본다. 옛 SubLog는 구독 하나에 금액 하나라 가격 인상 · 실제 청구액을 담을 수 없었다. 테이블 설계는 M1 DATA_MODEL에서.
- 지금 혼자여도 모든 데이터에 소유자를 둔다 — 다른 사용자를 열 때 테이블을 다시 짜지 않으려고.

### 이번 세션 커밋
- `4ed96af` 문서 세트 · `150fbdb` .gitattributes · `272d11d` .editorconfig

### 다음에 할 일
- 스택 고르기(PLAN M0). GitHub 저장소 설명이 "구독 서비스 관리 데스크톱 앱"으로 되어 있어 웹앱으로 고칠지 사용자에게 묻는다.
