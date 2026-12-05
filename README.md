# DejaDue

매달 돌아오는 구독 결제를 폰과 PC에서 같이 보고, 예정 금액과 실제로 낸 금액을 남기고, 결제일 전에 웹 푸시 · 메일로 알림을 받는 개인용 웹앱(PWA).

옛 데스크톱 앱 [SubLog](https://github.com/sagming40/SubLog)를 서버 + DB + 웹으로 다시 설계하고 있다. 지금은 **M2(뼈대 + 계정)** — 계정 API와 웹 앱 뼈대가 있고, 화면은 아직 없다. 단계와 진행은 [docs/PLAN.md](docs/PLAN.md).

## 스택

| | |
|---|---|
| 서버 | ASP.NET Core(.NET 11, C#) · EF Core · Identity · PostgreSQL 18 |
| 웹 | Angular 22(TypeScript 6.0, zoneless) · Tailwind 4 · Spartan · Orval(OpenAPI → API 클라이언트) |
| 개발 | Docker Compose(PostgreSQL · Mailpit) · xUnit + Testcontainers · Vitest |

고른 이유는 [docs/decisions/](docs/decisions/README.md).

## 폴더

| | |
|---|---|
| `server/` | API(`src/DejaDue.Api`) · 테스트(`tests/`). `server/openapi/`는 빌드가 쓰는 OpenAPI 문서 |
| `web/` | Angular 앱. `web/src/app/api/`는 Orval이 만든 코드라 손으로 고치지 않는다 |
| `docs/` | 요구사항 · 설계 · 결정 · 개발 일지 |

## 로컬에서 띄우기

필요한 것: .NET SDK 11.0.100 이상(`global.json`), Node 24.15 이상, Docker Desktop.

1. **DB · 메일** — `.env.example`을 `.env`로 복사해 `POSTGRES_PASSWORD`를 채운 뒤:
   ```powershell
   docker compose up -d --wait
   ```
   PostgreSQL은 `localhost:5442`, 개발용 메일(Mailpit)은 `http://localhost:8025`에서 본다.
2. **서버** — 연결 문자열은 저장소 밖(user-secrets)에 둔다. 비밀번호는 `.env`와 같은 값.
   ```powershell
   dotnet tool restore
   dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5442;Database=dejadue;Username=dejadue;Password=<.env 값>" --project server/src/DejaDue.Api
   dotnet ef database update --project server/src/DejaDue.Api
   dotnet run --project server/src/DejaDue.Api
   ```
   `http://localhost:5210/api/health` → `Healthy`, API 문서 화면은 `http://localhost:5210/scalar`.
3. **웹**
   ```powershell
   cd web
   npm ci
   npm start
   ```
   `http://localhost:4200` — `/api` 요청은 개발 서버가 5210으로 넘긴다(같은 출처).

처음 한 번 위를 마친 뒤로는 저장소 안 어디서든 한 줄이면 된다 — DB · 메일 컨테이너를 띄우고(준비될 때까지 기다림) 마이그레이션을 적용한 뒤 서버와 웹을 같이 실행한다. Ctrl+C 한 번에 서버 · 웹이 같이 꺼지고 컨테이너는 남는다.

```powershell
dotnet scripts/dev.cs
```

## 자주 쓰는 명령

| | |
|---|---|
| `dotnet test server/DejaDue.slnx` | 서버 테스트(Docker Desktop 필요 — 테스트 DB를 따로 띄운다) |
| `npm test` (`web/`) | 웹 테스트 |
| `npm run api` (`web/`) | 서버 API를 고친 뒤 — 서버를 빌드하면 `server/openapi/`가 바뀌고, 이 명령이 `web/src/app/api/`를 다시 만든다 |

## 문서

| 문서 | 내용 |
|---|---|
| [요구사항](docs/REQUIREMENTS.md) | 무엇을 만들고 무엇을 만들지 않는지 — 기능 번호 · 우선순위, 외부 데이터(환율 · 웹 푸시 · 메일) 조건, 구현 전에 따라가 본 경우 |
| [아키텍처](docs/ARCHITECTURE.md) | 코드 구조, 화면 경로, API 계약(인증 · 오류 규칙 · 요청 횟수 제한), 인증 흐름, 개발 환경 |
| [데이터 모델](docs/DATA_MODEL.md) | 무엇을 어디에 왜 저장하는지, 저장하지 않고 계산하는 것 |
| [화면 설계](docs/DESIGN.md) | 화면 목록 · 이동 · 화면별 규칙, 색 · 글꼴 · 움직임 ([목업](docs/mockups/README.md)) |
| [개발 계획](docs/PLAN.md) | 단계(M0 ~ M7)와 완료 기준, 진행 현황 |
| [결정 기록](docs/decisions/README.md) | 왜 이렇게 정했는지 — 결정 하나 = 파일 하나 |
| [DEVLOG](docs/DEVLOG.md) | 날짜별 작업 기록, 막힌 것 · 배운 것 ([지난 기록](docs/archive/README.md)) |

> 엔드포인트 목록은 서버가 만드는 OpenAPI 문서(`server/openapi/DejaDue.Api.json`)와 개발 서버의 Scalar 화면(`/scalar`)으로 대신한다.
