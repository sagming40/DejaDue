# 개발 일지

> 겪은 일 · 막힌 일 · 그때 배운 것을 적는다. **최신이 위.**
> 진행 상황은 [PLAN.md](PLAN.md), 결정의 이유는 [decisions/](decisions/README.md).

## 현재 상태
| 항목 | 내용 |
|---|---|
| 단계 | M2 · 뼈대 + 계정 (M1 ✅ 2026-12-02) |
| 진행 중 | M2 — PLAN M2 작업 8개 중 4개 끝(루트 · `server/` · EF Core + Identity 표 · 테스트 틀) |
| 다음에 할 일 | 5단계 계정 API — 가입 · 메일 확인 · 다시 보내기부터(Identity 등록 · 메일 대기 줄 · MailKit), 엔드포인트마다 테스트 |
| 기기별로 할 일 | 노트북 — `git pull` → .NET 11 SDK 설치 → `dotnet tool restore` → `.env` → `docker compose up -d --wait` → `user-secrets set`(연결 문자열, init은 안 함) → `dotnet ef database update --project server/src/DejaDue.Api` → VS Code가 권하는 확장 설치. 회사 PC · 집 PC는 세팅 끝 |

---

## 2026-12-02 (4) · 집 PC 개발 환경 세팅 (집 PC)

### 한 일
- 집 PC 클론은 `D:\_dev\DejaDue`(CLAUDE.md 기기 표). 원격과 같고 깨끗한 상태에서 시작.
- **.NET SDK 11.0.100 설치**(사용자, 공식 설치 파일) — release-metadata로 11.0 최신이 여전히 11.0.100(2026-11-10)인 것을 다시 봄. `dotnet --list-sdks` 9.0.316 · 11.0.100. 전역 DEVTOOLS "집 PC" 절(드라이브 사본 포함) 고침.
- 사용자가 순서대로 침: `dotnet tool restore`(dotnet-ef 11.0.0) → `.env` → `docker compose up -d --wait` → `user-secrets set` → `dotnet ef database update`. 관찰: db · mail `healthy`(5442 · 1025 · 8025), 마이그레이션 `20261202063939_Initial` 적용, `\dt`에 `users` · `user_claims` · `user_logins` · `user_tokens` · 이력 표, `dotnet test` 합계 2 · 성공 2(약 7초), `dotnet run --project` 뒤 `/api/health` → `Healthy`.
- VS Code 확장 — 추천 7개 중 빠진 3개 설치: Angular Language Service 22.2.0 · PostgreSQL 1.34.1 · GitHub Actions 0.32.3.

### 막힌 것
- 겪음: `dotnet run <경로>`는 "실행할 프로젝트를 찾을 수 없습니다" — 경로를 앱 인수로 받는다. `--project`를 붙인다.

### 다음에 할 일
- 5단계 계정 API — 가입 · 메일 확인 · 다시 보내기부터, 엔드포인트마다 테스트.

---

## 2026-12-02 (3) · M2 시작 — 설계 확정, 루트 · server/ · EF Core + Identity 표 · 테스트 틀 (회사 PC)

### 한 일
- **.NET SDK 11.0.100 설치**(사용자, 공식 설치 파일) — release-metadata로 11.0 최신이 11.0.100(2026-11-10, STS, 지원 종료 2028-11-14)인 것을 보고 받음. `dotnet --list-sdks` 10.0.404 · 11.0.100. 전역 DEVTOOLS · CLAUDE.md(드라이브 사본 포함) 고침.
- **M2 설계 · 순서 · 의존성** — 버전은 NuGet · npm · Docker Hub에서 다시 봄(2026-12-02). 사용자 확정: 계정 API는 `MapIdentityApi` 없이 직접, 메일은 대기 줄, 첫 계정은 가입을 잠깐 열어서, `user_settings` · NodaTime은 M3 → [decisions/0014](decisions/0014-account-api-handwritten.md), PLAN M2 작업 8개 · 완료 기준, ARCHITECTURE 5 · 10장.
- **1단계 루트**(사용자 타이핑) — `global.json`(11.0.100, `latestFeature`) · `compose.yaml`(Postgres 18.7 `127.0.0.1:5442` · Mailpit v1.34) · `.env.example`. 관찰: 루트 · `docs/`에서 `dotnet --version` 11.0.100, db · mail `healthy`, `select version()` 18.7, `uuidv7()` 동작, `data_directory` `/var/lib/postgresql/18/docker`, Mailpit 8025 → 200, `.env`는 ignore · `.env.example`은 통과.
- **2단계 `server/`**(사용자 타이핑) — `dotnet new sln`(`.slnx`) · `webapi --no-https`, 포트 5210, OpenAPI + Scalar, Problem Details, `/api` 묶음. 관찰: 빌드 경고 0, `/api/health` 200, `/scalar/` 200, `/api/nope` · `/nope` 404 `application/problem+json`. 예외 → 500(내부 메시지 숨김)은 스크래치에서.
- **3단계 EF Core + Identity**(사용자 타이핑) — `dotnet-ef` 로컬 도구, `IdentityUserContext<AppUser, Guid>`(역할 표 없음), snake_case, 표 `users` · `user_claims` · `user_logins` · `user_tokens`, 아이디 · 메일 유일 인덱스, DB 상태 검사, 연결 문자열은 user-secrets. 관찰: 이력 `20261202063939_Initial`, `users` 인덱스 pk · ux 둘, health 200. 스크래치에서 겪음: 사용자 키 `uuid_extract_version` = 7(Npgsql이 만듦), DB 컨테이너를 멈추면 health 503.
- **4단계 테스트 틀**(사용자 타이핑) — `tests/DejaDue.Api.Tests`(손으로 쓴 `.csproj`, `xunit.v3.mtp-v2` 4.0.3 · Mvc.Testing 11.0.0 · Testcontainers.PostgreSql 4.17.0), `AssemblyFixture`로 팩토리 · 컨테이너 하나를 같이 씀, 환경 `Testing`(user-secrets 안 읽음). 관찰: `dotnet test` 합계 2 · 성공 2(약 9초), 테스트 컨테이너는 끝나면 지워짐. 스크래치에서 기대값을 틀리게 하면 1건 실패하는 것도 봄.
- **VS Code 확장**(사용자 설치, 회사 PC) — Angular Language Service `Angular.ng-template` 22.2.0(6단계 템플릿 자동완성 · 타입 검사), PostgreSQL `ms-ossdata.vscode-pgsql` 1.34.1(개발 DB 5442 열어 보기 — 마켓플레이스 최신은 1.35.0인데 설치된 건 1.34.1, 이유는 안 봄). C# Dev Kit · Tailwind · Container Tools · GitHub Actions · EditorConfig는 이미 있었음. 저장소에 `.vscode/extensions.json`(추천 목록 7개)을 둬서 다른 기기에서 열면 VS Code가 설치를 권한다. ESLint · Vitest 확장은 6단계에서.
- 단계마다 Claude가 스크래치(`dotnet new` 결과 · 패키지 조합)를 먼저 돌려 보고 명령 · 코드를 보여 줌. 시험 DB · 시크릿은 지움.

### [설계]
- **사전 검증에서 발견**(aspnetcore main 소스, 2026-12-02): 보안 스탬프 검사 30분(→ 1분), 잠금 5회 · 5분, 토큰 1일, 쿠키 인증은 302 — .NET 10부터 JSON을 주고받는 Minimal API만 자동 401이라 `/api` 묶음에 `DisableCookieRedirect()`. 찾기 · 가입 응답 시간으로 계정이 새는 문제 → 메일 대기 줄. 가입 때 `DuplicateEmail` 오류가 0013 규칙을 깸 → `CreateAsync` 전에 가름. `SmtpClient`는 .NET 문서가 새 코드에 쓰지 말라 함 → MailKit.
- **스크래치에서 발견**: Identity 기본 메일 인덱스(`EmailIndex`)는 유일이 아니다 → DB 유일 인덱스로(DATA_MODEL "메일 유일"). OpenAPI 문서가 3.2.0으로 나온다 — Orval이 읽는지 6단계에서.
- 비밀값: 서버가 읽는 것은 `dotnet user-secrets`, Compose가 읽는 DB 비밀번호는 `.env`(ARCHITECTURE 8장). 키 형식은 UUID v7(DATA_MODEL 2장).
- 처음 목록에 없던 패키지 둘을 사용자 확인 뒤 추가: `EFCore.NamingConventions` 11.0.0(2026-11-20) · `Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore` 11.0.0.

### 막힌 것
- **연결 문자열에 꺾쇠가 들어감** — 증상: 저장된 값이 `Password=<…>`. 원인: 안내에 쓴 `<…>` 자리표시를 그대로 감쌈. 해결: 꺾쇠 빼고 `set` 다시(같은 키라 덮어씀). 배운 것: 사용자가 칠 값 자리는 `여기에비밀번호`처럼 기호 없이 쓴다. 값은 출력하지 않고 파일을 읽어 "자리표시 · `.env`와 같은지"만 비교했다.
- **마이그레이션 폴더가 소문자** — 증상: `Data/migrations`, 네임스페이스 `DejaDue.Api.Data.migrations`. 원인: `--output-dir`을 소문자로 침. 해결: `database update 0` → `migrations remove` → 빈 폴더 지움(Windows는 대소문자를 안 가려 남은 폴더를 다시 씀) → `migrations add` 다시. 배운 것: 처음 마이그레이션은 DB가 비어 있을 때 바로잡는 게 싸다.
- **`dotnet test`가 VSTest 오류로 빌드 실패** — 증상: "Testing with VSTest target is no longer supported by Microsoft.Testing.Platform on .NET 10 SDK and later". 원인: .NET 10 SDK부터 새 실행기는 `global.json` `test.runner`로 켜야 한다. 스크래치에서는 구경하려고 돌린 `dotnet new xunit3`이 이 줄을 몰래 넣어 통과했고, 안내에서 빠짐. 해결: 루트 `global.json`에 `"test": { "runner": "Microsoft.Testing.Platform" }`. 배운 것: 템플릿을 시험으로 돌린 뒤에는 바뀐 파일(`git status`)을 본다.
- 겪음: xunit v3 템플릿(4.0.3)은 net10.0까지만 고를 수 있고 SDK 내장 `xunit`은 v2(2.9.3) → `.csproj`는 손으로. `dotnet sln add`는 참조 프로젝트까지 다시 넣으려다 "이미 있다"로 저장을 안 한다 → `--include-references false`.
- `dotnet run`이 `ASPNETCORE_URLS`보다 `launchSettings.json`을 따라 5210에 떴다(스크래치 시험 중). 시험은 그 포트로 함.

### 이번 세션 커밋
- `c242b7c` docs: 회사 PC에 .NET SDK 11.0.100 설치
- `a0bcb44` docs: M2 시작 — 계정 API는 직접, 메일은 대기 줄로(decisions/0014), PLAN M2
- `20f3468` chore: 루트 — global.json · compose · .env.example
- `3ff9b6d` docs: PLAN M2 루트 파일 ✓ · DEVLOG 현재 상태
- `a0d19b6` feat(server): 솔루션 · API 프로젝트 — 상태 확인, OpenAPI + Scalar, Problem Details
- `2c162e8` feat(server): EF Core + Identity 표 · 첫 마이그레이션, DB 상태 검사
- `92acfb8` · `3a4d9a0` · `4087b51` docs: DEVLOG 기록 · 기기별 순서
- `1da8732` test(server): 테스트 틀 — xUnit v3(MTP) + Testcontainers + WebApplicationFactory

### 다음에 할 일
- 5단계 계정 API — 가입 · 메일 확인 · 다시 보내기부터, 엔드포인트마다 테스트.
- 노트북에서 이어갈 때: .NET 11 SDK 설치 → `dotnet tool restore` → `.env` · user-secrets.

---

## M1 · 설계 (2026-12-01 ~ 12-02) — [archive/DEVLOG_M1.md](archive/DEVLOG_M1.md)

화면 13개와 와이어로 요구사항 빈 곳을 메웠다. 홈은 한 달 세로 피드(0008)이고, PC는 왼쪽 날짜 자를 둔다(0011). DATA_MODEL · ARCHITECTURE를 확정하고, 디자인 방향은 G1 "밤하늘의 일력"(0009), 화면 재료는 Spartan + 브라우저 기본 움직임(0010)으로 정했다. 계정은 아이디 로그인 · 가입 · 찾기 · 탈퇴를 정석대로 하기로 하고(0012 · 0013) 단계를 M7까지 나눴다.

---

## M0 · 요구사항 · 스택 고르기 (2026-12-01) — [archive/DEVLOG_M0.md](archive/DEVLOG_M0.md)

옛 SubLog를 서버 + DB + PWA로 다시 설계하기로 하고(0001), 스택을 ASP.NET Core(.NET 11) · Angular 22 · PostgreSQL 18 · GitHub Actions로 정했다(0002 ~ 0007). 외부 데이터 조건을 공식 페이지로 확인했고, 닫기 점검에서 S 기능 단계(M6)를 더했다.
