# 개발 계획

> **무엇을 어떤 순서로 만들고, 어디까지 왔는지** 적는 문서다. 진행 상황은 여기에만 둔다.
> 무엇을 만드는지는 [REQUIREMENTS.md](REQUIREMENTS.md), 겪은 일은 [DEVLOG.md](DEVLOG.md), 결정의 이유는 [decisions/](decisions/README.md).

## 1. 목표
구독 결제를 폰(Android)과 PC에서 같이 보고, 예정 금액과 실제로 낸 금액을 남기고, 결제일 전에 웹 푸시 · 메일로 알림을 받는 개인용 웹앱을 만든다. 내가 매일 쓰는 것이 첫 목표이고, 그 과정에서 백엔드 · 프론트엔드 · DB를 옛 SubLog보다 정교하게 설계해 보는 것이 두 번째 목표다.

첫 목표 지점: REQUIREMENTS의 M 기능이 배포된 서버에서 돌고, 내 실제 구독을 옮겨 한 달 동안 알림과 실제 결제 기록이 빠짐없이 쌓이는 것.

## 2. 진행 현황
| 단계 | 내용 | 상태 |
|---|---|---|
| M0 | 요구사항 · 스택 고르기 | ✅ 2026-12-01 |
| M1 | 설계 — 화면 흐름 · 거친 목업 → DATA_MODEL → ARCHITECTURE → DESIGN · 시안 비교 | ✅ 2026-12-02 |
| M2 | 뼈대 + 계정 — 프로젝트 · DB · 화면 틀, 가입 · 메일 확인 · 로그인 · 비밀번호 찾기 · 탈퇴(F-01), 개발용 메일(Mailpit) | 🔄 |
| M3 | 구독 · 카테고리 · 결제수단(F-02 · 03 · 04 · 07 · 12) | ⬜ |
| M4 | 결제 회차 · 가격 이력 · 환율 · 대시보드 | ⬜ |
| M5 | 알림(웹 푸시 + 메일) · PWA · 백업 | ⬜ |
| M6 | 배포 · 내 구독 옮기기 · 한 달 써 보기 | ⬜ |
| M7 | S 기능 — 통계(F-15) · 카탈로그(F-16) · 옛 SubLog 가져오기(F-17) · 설치 패키지(F-21) · 달력(F-22) · 2단계 인증 · 패스키(F-23) | ⬜ |

표기: ⬜ 시작 전 / 🔄 진행 중 / ✅ 완료 + 날짜. 계획에 없던 작업은 `*(계획에 없던 작업)*`.

**단계 번호를 하나씩 밀었다**(2026-12-02, [decisions/0012](decisions/0012-accounts-signup-reset.md)): 계정 기능이 늘어 옛 M2(뼈대 — 로그인 · 구독 · 카테고리 · 결제수단)를 M2 · M3로 나눴다. 그 전에 쓴 결정(0003 ~ 0011)의 M3 ~ M6은 지금 **M4 ~ M7**이다(결정은 고치지 않는다). 다른 문서는 새 번호로 맞췄다.

## 3. 단계별 작업과 완료 기준
완료 기준은 속을 수 없는 형태로만 쓴다: 테스트 건수, 응답 코드, 실제 기기에서 한 동작. M1부터는 그 단계를 시작할 때 채운다.

**M1 순서** (2026-12-01 사용자와 정함): 화면을 먼저 그려야 요구사항 빈 곳과 데이터 모델이 보인다 — 화면 흐름 · 거친 목업(와이어)으로 REQUIREMENTS를 고친 뒤 DATA_MODEL, ARCHITECTURE, 마지막에 DESIGN 방향과 시안 2 ~ 3개를 와이어에 입혀 비교한다(부품 모음 · 움직임 도구도 이때).

**뒤 단계로 미룬 칸** (M0 · M1 닫기 점검에서 모음 — 원본은 각 결정 · 문서, 번호는 새 번호): CSRF · 쿠키 속성 · Identity 기본값(잠금 · 토큰 유효 시간) · 글꼴 라이선스 · 용량 · PC 설정 화면 · G1을 홈 밖 화면에 입히기(M2, 0005 · 0012 · DESIGN 4장 · 0009) · 차트(M4, 0003) · 메일 업체 · 오프라인 캐시 범위 · Android 설치 안 한 사이트 푸시 실기기 확인(M5, 0006 · 0003 · REQUIREMENTS 5장) · CSV 읽고 쓰기 도구 · 탈퇴 대화상자의 "먼저 백업 받기" 버튼(M5, F-14 · 0017) · 배포 서버(M6, 0007) · SQLite 읽기 · 설치 패키지 도구 · 서명(M7, F-17 · F-21).

### M2 · 뼈대 + 계정

**M2 순서** (2026-12-02 사용자와 정함): 서버 → DB → 테스트 틀 → 계정 API(엔드포인트마다 테스트와 같이) → 프론트 → 화면 → 스크립트 · CI. 코드는 타이핑 학습 모드(CLAUDE.md). 계정 API는 직접 짜고 메일은 대기 줄로([decisions/0014](decisions/0014-account-api-handwritten.md)). `user_settings` · NodaTime은 M3로 미룬다 — M2에서는 쓰지 않고, 나중에 마이그레이션으로 기존 사용자에 기본값을 채운다.

- [x] 루트 — `global.json`(SDK 11.0.100) · `.gitignore` · `compose.yaml`(PostgreSQL 18.7 `5442` · Mailpit v1.34) (2026-12-02, db · mail healthy, `uuidv7()` 동작)
- [x] `server/` — 솔루션 · API 프로젝트, 상태 확인, OpenAPI + Scalar, Problem Details (2026-12-02, `/api/health` 200 · 없는 주소 404 problem+json · OpenAPI 3.2.0 — Orval 단계에서 3.2를 읽는지 볼 것)
- [x] EF Core + Npgsql + Identity 표, 첫 마이그레이션(`dotnet-ef` 로컬 도구). 키가 UUID v7로 만들어지는지 확인 (2026-12-02, 표 4개 · 아이디 · 메일 유일 인덱스, 키 v7 · DB 꺼지면 health 503은 스크래치에서)
- [x] 테스트 프로젝트 — xUnit v3 + Testcontainers + `WebApplicationFactory` (2026-12-02, `dotnet test` 2건 통과 — health 200 · 컨테이너 DB에 마이그레이션 다 적용)
- [x] 계정 API — 가입 · 메일 확인 · 다시 보내기 → 로그인 · 로그아웃 · 나 · 잠금 → 아이디 · 비밀번호 찾기 · 재설정 → 비밀번호 · 메일 바꾸기 · 다른 기기 로그아웃 → 탈퇴 → 요청 횟수 제한. CSRF · 쿠키 속성 · 비밀값 두는 곳은 로그인 차례에 공식 문서로. 🔄 가입 4조각 끝(Identity 등록 · 메일 대기 줄 · 가입 엔드포인트 · 테스트 8건) (2026-12-03, 엔드포인트는 curl로 202 · 400 · Mailpit 수신, ④ 테스트는 `dotnet test` 10/10 — health 2 + 가입 8). 메일 확인 · 다시 보내기 끝 (2026-12-04, `dotnet test` 19/19 — 확인 5 · 다시 보내기 4, curl로 204 · 400 · 202 · Mailpit 수신). 로그인 · 로그아웃 · 나 · 잠금 끝 (2026-12-04, `dotnet test` 30/30 — 로그인 11, curl로 CSRF 403 · 202). 아이디 · 비밀번호 찾기 · 재설정 끝 (2026-12-05, `dotnet test` 44/44 — 찾기 · 재설정 14, curl로 202 · 재설정 204 · 다시 쓴 링크 400). 비밀번호 · 메일 바꾸기 · 다른 기기 로그아웃 끝 (2026-12-05, 0016, `dotnet test` 70/70 — 비밀번호 · 다른 기기 11 · 메일 바꾸기 15, curl로 메일 바꾸기 202 · 확정 204 · 옛 주소 안내 메일). 탈퇴 끝 (2026-12-05, 0017, `dotnet test` 82/82 — 탈퇴 12, 남는 행 0건 · users 외래 키 모두 CASCADE를 DB 목록으로, curl로 204 · 다른 기기 401 · 안내 메일). 요청 횟수 제한 끝 (2026-12-05, 0018, `dotnet test` 95/95 — 제한 13, curl로 6번째 429 + Retry-After · 같은 주소 메일 1통). **계정 API 끝 (2026-12-05)**
- [x] `web/` — `ng new`(TypeScript 6.0) · `/api` 프록시 · Tailwind · Spartan(G1 테마) · Orval 클라이언트(TS 6.0 · Angular 22와 맞는지). 🔄 `ng new` 끝(2026-12-05, Angular 22.3 · TS 6.0.3 · Tailwind 4.3.5 · Vitest 5.1.2, `ng test` 2/2). `/api` 프록시 끝(2026-12-05, 브라우저 4200에서 로그인 204 → `/me` 200, Secure 쿠키가 `http://localhost`에서 붙음). Spartan 설치 · G1 테마 끝(2026-12-05, 0019, 어둡게 · 밝게 대비를 브라우저에서 잼, 글꼴 8조각 188KB). Orval 클라이언트 끝(2026-12-05, 0020, 서버 빌드가 쓴 OpenAPI 3.2 문서에서 `AuthService` 16개, `tsc --noEmit`(TS 6.0.3 strict) 오류 0, 다시 생성해도 diff 0). **`web/` 끝 (2026-12-05)**
- [ ] 계정 화면 7개 + 설정 > 계정, 로그인 가드 · 401 인터셉터. PC 설정 화면 · G1을 홈 밖 화면에 입히기(DESIGN 4장). 🔄 설계 끝(2026-12-05, 0021 · DESIGN 3장 문구). helm 부품 13개 · DESIGN 값으로 덮기 끝(2026-12-05, `cn`이 `text-body`를 색으로 본 것 고침). `core/auth` 세션 · 가드 · 401 인터셉터 끝(2026-12-05, `tsc` 0 · `ng test` 2/2). 주소 뼈대 끝(2026-12-05, 화면 11개 · 로그인 묶음 → 로그인 전 묶음 → 메일 링크 둘, 브라우저에서 비로그인 `/` → `/login?returnUrl=%2F` · 로그인 뒤 `/login` → `/` · `/confirm-email`은 둘 다 열림). 로그인 화면 끝(2026-12-06, 시안 I · 로그인 전 틀 `auth-layout`, 브라우저에서 400 · 403 + 다시 보내기 · 204 → returnUrl · 429). 가입 화면 끝(2026-12-06, 브라우저에서 칸 검사 네 칸 · 202 → `/signup/sent` · Mailpit 확인 메일 · 중복 ID 400 — 닫힌 화면은 아직). `/signup/sent` 끝(2026-12-08, 클라우드 세션에서 Claude가 작성 — API는 Playwright로 흉내, 실제 서버 · Mailpit 확인은 아직). `/confirm-email` 끝(2026-12-08, 같은 방식 — 실제 링크 확인은 아직). ID 찾기 · 비밀번호 찾기 끝(2026-12-08, 같은 방식 — 실제 메일 확인은 아직). 재설정 끝(2026-12-08, 같은 방식 — 실제 링크 확인은 아직). 실제 서버 · Mailpit으로 가입 → 다시 보내기 → 메일 확인 → 찾기 둘 → 재설정 → 로그인 확인 끝(2026-12-10, 집 PC). `/reset-password`는 로그인해도 연다(2026-12-10)
- [ ] `scripts/*.cs`(DB 띄우기 · 개발 서버 · 테스트 · 클라이언트 생성) · `.github/workflows/ci.yml`(api · web · contract · audit — images는 M6). 🔄 `scripts/dev.cs` 끝(2026-12-05, 컨테이너 → 마이그레이션 → 서버 + 웹, Ctrl+C 뒤 5210 · 4200 비움을 사용자 실행으로 확인)
- **완료 기준**: `dotnet test`가 계정 흐름마다(가입 · 중복 아이디 · 중복 메일 · 메일 확인 전 로그인 · 잠금 · 찾기 두 가지에서 없는 계정 · 재설정 토큰 재사용 · 다른 기기 로그아웃 · 탈퇴 · 남의 계정 · 로그인 없이 401) 통과한 건수를 적는다. 개발 서버에서 가입 → Mailpit에 온 확인 메일 → 로그인 → 비밀번호 찾기 → 재설정 → 탈퇴를 브라우저로 끝까지 한다(폰 너비 · PC 너비). CI 4개 job이 main에서 초록이다.

### M1 · 설계
- [x] 화면 목록 · 이동 · 거친 와이어 — [DESIGN.md](DESIGN.md) 1 ~ 3장, [mockups/Flow.html](mockups/Flow.html) (2026-12-01, 사용자 검토 전)
- [x] 와이어에서 찾은 빈 곳을 REQUIREMENTS에 — F-01 · 06 · 07 · 10 · 12 · 13 보강, F-22(달력, S) 추가, 4장 질문 2개 (2026-12-01)
- [x] 홈 배치 고르기 — 8안([mockups/PcLayouts.html](mockups/PcLayouts.html)) 중 E 세로 피드 + 위쪽 메뉴 · 탭 3개, [decisions/0008](decisions/0008-home-feed-top-menu.md) · DESIGN 1 ~ 3장 (2026-12-02) *(계획에 없던 작업 — 사이드바 안이 딱딱하다는 의견에서 나옴)*
- [x] 와이어 사용자 검토 → 고칠 것 반영 — 홈 · PC 구독 · 흐름 보드를 0008 뼈대로 다시 그림(2026-12-02, 결제 화면은 홈에 합침). 사용자 검토 중 — 건너뜀은 되돌리기 알림(DESIGN 3장), PC 오른쪽 보조 칸 → 왼쪽 날짜 자 · 카테고리 띠([decisions/0011](decisions/0011-pc-home-day-ruler.md)), 외화 원화 칸 · 금액 막기 · 구독 · 설정 · 백업 판단 6개는 그대로, PC 설정 화면은 M2, 계정 와이어까지 사용자 확정 · 로그인은 아이디로 · 아이디 찾기([decisions/0013](decisions/0013-login-id-find-id.md)) (2026-12-02 사용자 검토 끝)
- [x] DATA_MODEL — [DATA_MODEL.md](DATA_MODEL.md): 표 10개, REQUIREMENTS 4장 질문 14개의 답 (2026-12-02 사용자 확정 — 개발하다 걸리면 다시 묻는다)
- [x] ARCHITECTURE — [ARCHITECTURE.md](ARCHITECTURE.md): 화면 경로 · API 계약 · 인증 흐름 · 예약 작업 주기 · Postgres 포트 5442 (2026-12-02 사용자 확정)
- [x] DESIGN 방향 한 문장 · 시안 2 ~ 3개 비교 · 화면 재료 · 움직임 도구 — 방향은 G1(어두운 바탕 · 민트 · 큰 명조 날짜)로 확정, [decisions/0009](decisions/0009-design-night-almanac.md) · DESIGN 4장 (2026-12-02, 시안 8개 비교). 화면 재료 Spartan · 움직임은 브라우저 기본으로 확정, [decisions/0010](decisions/0010-ui-spartan-native-motion.md) · [mockups/Kit.html](mockups/Kit.html) (2026-12-02). 간격 · 글자 크기 7단계 · 카테고리 팔레트 A · 색 대비를 재서 고친 값, DESIGN 4장 · [mockups/Tokens.html](mockups/Tokens.html) (2026-12-02)
- [x] 계정 기능을 정석대로 — 가입 · 메일 확인 · 비밀번호 찾기 · 탈퇴, 가입은 서버 설정으로 켜고 끔. REQUIREMENTS F-01 · F-23 · F-24, [decisions/0012](decisions/0012-accounts-signup-reset.md), ARCHITECTURE 3 · 5 · 8장, DATA_MODEL 2장, DESIGN 1 · 3장, 와이어 Signup · ForgotPassword · Account · Login, 단계 나누기 (2026-12-02) *(계획에 없던 작업 — 와이어 검토 중 사용자가 짚음)*
- **완료 기준**: REQUIREMENTS · DATA_MODEL · ARCHITECTURE · DESIGN 4개가 사용자 확인을 받고, REQUIREMENTS 4장 질문 14개마다 DATA_MODEL 5장에 답이 있고(결정 0008 ~ 0013), M 기능(F-01 ~ F-14)마다 DESIGN 화면 · 와이어가 있다. 목업 35장이 정적 서버에서 스크립트 오류 없이 뜨고 보드 안 iframe 97개가 모두 200이다.

### M0 · 요구사항 · 스택 고르기
- [x] 요구사항 다시 정하기 — [REQUIREMENTS.md](REQUIREMENTS.md), 왜 웹 + 서버인지 [decisions/0001](decisions/0001-web-server-pwa.md) (2026-12-01)
- [x] 서버 고르기 — ASP.NET Core(.NET 11) + EF Core, [decisions/0002](decisions/0002-server-aspnet-core.md) (2026-12-01)
- [x] 나머지 칸 고르기 — 프론트 Angular 22 [0003](decisions/0003-frontend-angular.md) · 백엔드 부품과 예약 작업 [0004](decisions/0004-backend-parts-jobs.md) · 인증 [0005](decisions/0005-auth-identity-cookie.md) · 알림 [0006](decisions/0006-notifications-push-mail.md) (2026-12-01). 화면 재료 · 차트 · 메일 업체는 뒤 단계로 미룸(각 결정에 적음)
- [x] 외부 데이터 확인 — 환율 API · 웹 푸시(Android) · 메일 발송 조건을 공식 페이지로 (REQUIREMENTS 5장, 2026-12-01). Android에서 설치 안 한 사이트도 푸시를 받는지는 공식 문구를 못 찾아 M4 실제 폰 확인으로 넘김
- [x] 명령 묶기 · CI/CD — C# 파일 스크립트 · GitHub Actions · 사람이 시작하는 배포, [decisions/0007](decisions/0007-commands-ci-cd.md) (2026-12-01) *(계획에 없던 작업 — 사용자가 빠진 칸으로 짚음)*
- [x] 작업 방식 정하기 — 기본은 타이핑 학습 모드, 사용자가 요청할 때만 자동 작업. 루트 [CLAUDE.md](../CLAUDE.md) "작업 방식" (2026-12-01)
- **완료 기준**: 칸별 선택이 decisions에 사용자 확정으로 남고, REQUIREMENTS 5장의 "확인 전"이 공식 출처 · 확인 날짜가 있는 표로 바뀐다.
