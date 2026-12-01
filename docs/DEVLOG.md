# 개발 일지

> 겪은 일 · 막힌 일 · 그때 배운 것을 적는다. **최신이 위.**
> 진행 상황은 [PLAN.md](PLAN.md), 결정의 이유는 [decisions/](decisions/README.md).

## 현재 상태
| 항목 | 내용 |
|---|---|
| 단계 | M0 · 요구사항 · 스택 고르기 |
| 진행 중 | 스택 확정(2026-12-01): ASP.NET Core(.NET 11) · Angular 22(TS 6.0) · PostgreSQL 18 — decisions 0002 ~ 0006 |
| 다음에 할 일 | M0 닫기 점검(`milestone-close`) → M1 설계(DATA_MODEL · ARCHITECTURE · DESIGN · 목업) |
| 기기별로 할 일 | 노트북 — .NET 11 SDK 설치(지금 9.0.313뿐, 사용자가 직접). Angular CLI는 코드 시작할 때 |

---

## 2026-12-01 (5) · 명령 묶기 · CI/CD (노트북)

### 한 일
- 사용자가 "CI/CD랑 명령 묶는 스택을 안 정했다"고 짚었다. just · Task · Babashka · Mix는 써 봐서 빼고 **C# 파일 스크립트 하나**(`dotnet scripts/x.cs`, .NET SDK 10.0.100부터), CI는 처음에 Azure Pipelines를 골랐다가 공식 문서를 본 뒤 **GitHub Actions**로 → [decisions/0007](decisions/0007-commands-ci-cd.md).

### [설계]
- mise를 빼도 되는 이유: 기기 간 버전 맞추기는 `global.json`(.NET SDK) · `engines` · `.nvmrc`(Node)로 거의 된다.
- Azure Pipelines(Microsoft Learn 2026-12-01): 새 조직은 공개 프로젝트를 못 만든다("retired"). 비공개 무료 몫은 작업 1개 · 60분 · 월 1,800분이고 Azure 구독 연결 + 결제 설정이 필요하다. 이걸 보여 주고 사용자가 GitHub Actions로 바꿨다.
- PlayLedger `ci.yml`에 없던 `contract` job을 더했다 — OpenAPI로 다시 만든 클라이언트가 커밋된 것과 다르면 실패.

### 이번 세션 커밋
- `ebffe9d` 0007
- 같은 날 이어서: 작업 방식을 정했다 — **기본은 타이핑 학습 모드, 사용자가 요청할 때만 자동 작업**(사용자 결정). 루트 `CLAUDE.md`를 만들어 작업 방식(전역과 다르게) · 문서 지도 · 확인에 쓴 곳 · 함정 · 기기를 적었다(이 커밋).

---

## 2026-12-01 (4) · 외부 데이터 조건 확인 (노트북)

### 한 일
- REQUIREMENTS 5장 "확인 전"을 공식 출처 표로 바꿨다: 수출입은행 환율 API · Android 웹 푸시 · WebPush 라이선스 · Resend · Amazon SES.

### 막힌 것
- 수출입은행 명세 페이지가 요약 도구로는 연결 끊김 → 인증서 검증 실패로 안 열렸다. curl로 쿠키를 유지하며 받으니(첫 시도는 리다이렉트 50번 반복) 원문 HTML이 왔다. 배운 것: 이 사이트는 쿠키 없이 부르면 리다이렉트를 계속 돈다.
- Android에서 설치 안 한 사이트도 웹 푸시를 받는지 딱 잘라 적은 공식 문서를 못 찾았다(Chrome TWA 알림 문서는 404). M4 실제 폰 확인으로 넘겼다.

### [설계]
- 환율 API는 영업일 11시 전후 갱신이고 그 전 · 비영업일엔 null, 값은 쉼표 든 문자열, 인증키는 2년 지나면 파기된다 → 받는 시각 · 파싱 · 키 파기 알림을 요구로 적었다(5장 아래 목록).
- SES는 샌드박스여도 "인증한 내 주소로만"이면 쓸 수 있지만, 혼자 쓰는 앱엔 Resend(하루 100통 · SMTP)가 더 단순하다 — 유력 후보로만 두고 M4에서 확정.

### 이번 세션 커밋
- 이 블록과 같은 커밋

---

## 2026-12-01 (3) · 나머지 칸 — 프론트 Angular, 백엔드 부품 · 인증 · 알림 (노트북)

### 한 일
- 백엔드 칸은 사용자가 "잘 몰라서 추천대로, 개발하다 의문이 생기면 묻기"로 받았다 → [0004](decisions/0004-backend-parts-jobs.md) · [0005](decisions/0005-auth-identity-cookie.md) · [0006](decisions/0006-notifications-push-mail.md).
- 프론트는 처음에 React + Vite + TS를 제안했는데, 사용자가 "React라 지겹다, shadcn · Magic UI · Aceternity는 나중에 써 봐도 된다"며 전제를 다시 보자고 했다. Angular · Vue · Svelte · Blazor WASM · Solid를 놓고 **Angular 22**를 골랐다 → [0003](decisions/0003-frontend-angular.md).
- 사용자가 "UI 컴포넌트를 골라야 예쁘게 나온다"는 강박을 스스로 짚었다. 예쁨은 디자인 결정(색 · 글꼴 · 간격 · 위계 · 일관성)에서 오고, 라이브러리는 어려운 동작(접근성 · 키보드 · 포커스)을 사 오는 것이라고 정리했다 — 그래서 Angular CDK · `@angular/aria`(동작만) + 우리 DESIGN 값으로 간다.

### [설계]
- 버전은 NuGet · npm 레지스트리를 스크립트로 직접 조회했다(2026-12-01). 조회 중 찾은 것:
  - Angular 22.3의 `@angular/compiler-cli` · `@angular/build` peer가 `typescript >=6.0 <6.1` → TS 7을 못 쓴다.
  - openapi-typescript 7.13 peer가 `typescript ^5.x`, SvelteKit 3.4.1 peer가 `typescript ^6.0.0` — TS 7은 아직 주변 도구가 못 따라온다.
  - Hangfire.PostgreSql은 2023-07 뒤 릴리스가 없다 → 예약 작업은 직접 짜고 Quartz를 대안으로.
  - `@angular/service-worker` 22.3.0 타입 파일에 `SwPush`가 있다 → 웹 푸시 받는 쪽은 공식 패키지로.

### 이번 세션 커밋
- 이 블록과 같은 커밋(0003 ~ 0006)

### 다음에 할 일
- "현재 상태" 그대로.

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
