# CLAUDE.md

이 저장소에서 일하는 Claude가 지키는 규칙이다. 세션끼리는 기억을 공유하지 않으니 **이 파일과 `docs/`가 공용 노트**다.

**DejaDue**: 매달 돌아오는 구독 결제를 폰(Android) · PC에서 같이 보고, 예정 금액과 실제로 낸 금액을 남기고, 결제일 전에 웹 푸시 · 메일로 알림을 받는 개인용 웹앱(PWA). 옛 데스크톱 앱 [SubLog](https://github.com/sagming40/SubLog)(WPF)를 서버 + DB + 웹으로 다시 설계한다. 스택은 2026-12-01 stack-research 저장소에서 골랐다 — ASP.NET Core(.NET 11, C#) · Angular 22(TypeScript 6.0) · PostgreSQL 18([docs/decisions/](docs/decisions/README.md) 0001 ~ 0007).

## 문서 지도 (질문 하나 = 문서 하나)

| 질문 | 문서 |
|---|---|
| 지금 어디까지 왔고 바로 다음에 뭘 해? | [docs/DEVLOG.md](docs/DEVLOG.md) "현재 상태" |
| 목표 · 단계 · 진행 현황은? | [docs/PLAN.md](docs/PLAN.md) |
| 무엇을 만들고 안 만드나? 외부 데이터(환율 · 웹 푸시 · 메일) 조건은? 구현 전에 따라가 볼 경우는? | [docs/REQUIREMENTS.md](docs/REQUIREMENTS.md) |
| 어떤 화면이 있고 어떻게 오가? 화면별 규칙은? | [docs/DESIGN.md](docs/DESIGN.md) · 그림은 [docs/mockups/](docs/mockups/README.md) |
| 무엇을 어디에 왜 저장해? 무엇은 계산해? 4장 질문의 답은? | [docs/DATA_MODEL.md](docs/DATA_MODEL.md) |
| 코드가 어떻게 나뉘어? 화면 경로 · API 규칙 · 인증 · 개발 포트는? | [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) |
| 왜 이 스택 · 이 방식으로 정했어? 칸별 버전은? | [docs/decisions/](docs/decisions/README.md) |
| 끝난 단계에서 무슨 일이 있었어? | [docs/archive/](docs/archive/README.md) (단계별 DEVLOG) |

## 문서 규칙

기본은 전역 설정 "문서 체계" 절이다. 전역과 다르게 둔 것은 없다.

## 작업 방식

기본은 전역 설정 "작업 방식" 절이다. **전역 작업 방식과 다르게** 이 저장소는 아래를 따른다 — 서버(ASP.NET Core)와 프론트(Angular)가 둘 다 처음이라 손으로 익히는 게 목적이다(2026-12-01 사용자 결정: "기본은 타이핑 학습 모드에 내가 요청할 때만 자동 작업").

- **코드는 기본이 타이핑 학습 모드**: Claude는 파일에 코드를 쓰지 않고, 짧은 주석을 단 코드를 보여 준다(주석 규칙은 전역 "타이핑 학습 모드"). 사용자가 치고 "코드 검수!"라고 하면 오타 · 버그를 리뷰한다. 수정 지시는 "파일 위치 + 지금 코드 + 바꿀 코드"로.
  - 코드에 해당하는 것: C#(`.cs`, `scripts/*.cs` 포함), `.csproj` · `global.json` · `appsettings*.json`, EF Core 마이그레이션, Angular의 TypeScript · HTML 템플릿 · CSS, `angular.json` · `package.json` · `tsconfig*.json`, Dockerfile · compose, CI 워크플로(`.github/workflows/`).
  - **생성기 명령도 사용자가 친다**: `dotnet new` · `dotnet ef migrations add` · `ng new` · `ng generate` · Orval 생성 등. Claude는 명령과 "무엇이 생기는지"를 먼저 보여 주고, 생긴 파일을 같이 읽는다.
- **자동 작업은 사용자가 요청할 때만** 한다("이건 네가 써 줘" 등). 그때는 전역 "작업 방식"의 자동 작업 규칙(사전 검증 · 검증 관찰값 · 미리 못 본 의존성 예외)을 그대로 따른다.
- **도구 설치 · 의존성은 사용자가 직접 받는다**: .NET SDK · Angular CLI 설치, `dotnet add package` · `npm install` 모두. 큰 작업 전에 필요한 목록과 "왜 필요한지"를 먼저 보여 준다.
- **처음 나오는 것은 설명부터**: 짧게, 일상 비유로, 이 앱 어디에 쓰는지까지. 사용자가 아는 것에 빗대면 잘 통한다 — SubLog(WPF · MVVM · Repository), Go(`net/http` 미들웨어 · sqlc · goose), Python(FastAPI `Depends` · SQLAlchemy · Alembic), React, Svelte(cbt-journal), Elixir(Itinerail).
- **이미 익숙한 것**은 개념 설명을 줄이고 이 스택에서 달라지는 점만 짚는다: C# 문법 · LINQ · async/await · EF Core(SubLog), PostgreSQL · SQL, Docker Compose, Tailwind, GitHub Actions · PlayLedger 배포 방식.
- **문서 작성 · 목업 · 커밋 · push는 Claude가 알아서** 한다. 사용자는 코드 타이핑에 집중한다.
- 그 밖(사전 검증 · 검증 관찰값 · 마일스톤 닫기 전 점검)은 전역 설정 그대로.

**디자인은 도구보다 먼저** — 전역 "mockups/" 절. M1에서 DESIGN(방향 한 문장 · 색 · 글꼴 · 간격 · 움직임)과 시안을 정한 뒤 부품 모음 · 움직임 도구를 고른다. 예쁨은 디자인 결정에서 오고, 라이브러리는 어려운 동작(접근성 · 키보드 · 포커스)을 사 오는 것이다(2026-12-01 대화, DEVLOG (3)).

## 조사 · 확인 원칙

전역 "조사 · 확인 원칙"을 따른다. **버전 · 활동 · 지원 여부 · 외부 API 조건은 기억으로 쓰지 않는다.** 이 저장소에서 잘 됐던 곳:

| 알고 싶은 것 | 어디서 |
|---|---|
| NuGet 패키지 버전 · 날짜 · 대상 프레임워크 | `api.nuget.org/v3/registration5-semver1/<id>/index.json` · 검색 API(다운로드 수). Python이 PATH에 없으니 node로 읽는다 |
| npm 패키지 버전 · peer | `registry.npmjs.org/<이름>` · `api.npmjs.org/downloads` |
| .NET 지원 기간 | `builds.dotnet.microsoft.com/dotnet/release-metadata/releases-index.json` |
| 저장소 활동 · 릴리스 · 라이선스 | `gh api repos/소유자/이름` · `.../releases/latest` |
| 패키지 안에 무엇이 있나 | unpkg의 타입 파일(예: `@angular/service-worker`의 `SwPush`) |
| 외부 API 조건 | 공급자 공식 페이지를 직접 읽는다. 수출입은행 페이지는 쿠키를 유지해야 열린다(아래 함정) |

## 함정 (미리 알아 둘 것)

- **Postgres 포트**: 노트북 · 집 PC는 5432에 PostgreSQL 18이 서비스로 돈다. 이 프로젝트의 Docker Postgres는 **5442**다(PlayLedger 5434 · pc-buildcheck 5438 · Itinerail 5440과 겹치지 않게, ARCHITECTURE 8장). Postgres 18 이미지 볼륨은 `/var/lib/postgresql`(pc-buildcheck · cbt-journal에서 겪음).
- **.NET SDK**: 노트북은 9.0.313 · 11.0.100, 회사 PC는 10.0.404 · 11.0.100, 집 PC는 9.0.316 · 11.0.100(11.0.100은 세 기기 모두 2026-12-02 설치). .NET 11 SDK는 사용자가 깐다. 회사 PC C:는 2026-12-01에 정리해 44.8GB가 남았다(2026-12-02 사용자 화면).
- **TypeScript는 6.0**: Angular 22.3의 `@angular/compiler-cli` · `@angular/build` peer가 `>=6.0 <6.1`이다. TS 7을 넣지 않는다.
- **Python은 PATH에 없다**(전역). 스크립트는 node 또는 C# 파일 스크립트로.
- **수출입은행 사이트**: 쿠키 없이 부르면 리다이렉트를 계속 돈다(curl 50번). `curl -c jar -b jar`로 받는다. 환율 API 키는 2년 지나면 파기된다(REQUIREMENTS 5장).
- **폰(클라우드 세션)에서 작업하면 `ccr-…` 브랜치에 커밋된다**(main 아님, 2026-12-08에 겪음). 다음 기기에서 시작할 때 `git branch -r`로 보고 main에 fast-forward로 합친 뒤 push하고, 다 합친 브랜치는 지운다.
- **비밀값**(환율 API 키 · VAPID 키 · SMTP 비밀번호 · Aceternity UI Pro 키)은 저장소 · 문서에 적지 않는다. 위치만 적는다 — Bitwarden.

## 시작할 때 · 끝날 때

- **시작할 때**: [docs/DEVLOG.md](docs/DEVLOG.md) "현재 상태"와 [docs/PLAN.md](docs/PLAN.md) 진행 표를 읽고 `git status` · `git fetch` 뒤 원격과 비교한다(기기마다 따로 된 클론).
- **끝날 때**: DEVLOG 맨 위에 날짜 블록을 더하고 "현재 상태" · PLAN 상태를 고친 뒤 커밋하고 push한다(형식은 전역 "PLAN · DEVLOG").
- 원격 `origin`은 GitHub 공개 저장소 `sagming40/DejaDue`다(2026-12-01 사용자가 만듦). 공개 저장소라 실제 데이터 · 비밀값이 커밋되지 않게 `.gitignore`(`.env*` · `*.db`)를 지킨다.

## 기기

| 기기 | 경로 | 비고 |
|---|---|---|
| 노트북 | `C:\_dev\DejaDue` | 2026-12-01 시작. 2026-12-02 .NET SDK 11.0.100 설치 · 개발 DB · user-secrets |
| 회사 PC | `C:\_dev\DejaDue` | 2026-12-02 클론 · .NET SDK 11.0.100 설치. 도구는 전역 DEVTOOLS.md "회사 PC" 절 |
| 집 PC | `D:\_dev\DejaDue` | 2026-12-02 .NET SDK 11.0.100 설치 · 개발 DB · user-secrets 세팅. 도구는 전역 DEVTOOLS.md "집 PC" 절 |

## 말투

대화 말투는 전역 설정을 따른다. 문서 · 주석은 "~한다" 평서문, 화면 · 메일 문구는 합쇼체("~입니다" · "~해 주세요", 아이디는 "ID") — 2026-12-03 가입 API 문구에서 사용자가 정함. DESIGN · 목업의 해요체 예시 문구는 그 화면을 만들 때 맞춘다.
