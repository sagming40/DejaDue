# decisions — 결정 기록

> "왜 이렇게 정했나"를 남긴다. 결정 하나 = 파일 하나.
> 진행 상황은 [PLAN.md](../PLAN.md).

- 파일 이름: `NNNN-영문-slug.md` (4자리 번호, 순서대로)
- 지난 결정은 고치지 않는다. 뒤집으면 새 파일을 만들고 옛 파일 상태만 `대체됨 → NNNN`으로 바꾼다.

| 번호 | 결정 | 상태 |
|---|---|---|
| [0001](0001-web-server-pwa.md) | SubLog를 로컬 데스크톱이 아니라 서버 + DB + 웹앱(PWA)으로 다시 만든다, 이름 DejaDue | 채택 |
| [0002](0002-server-aspnet-core.md) | 서버는 ASP.NET Core(.NET 11, C#) + EF Core | 채택 |
| [0003](0003-frontend-angular.md) | 프론트는 Angular 22(TypeScript 6.0) SPA + PWA | 채택 |
| [0004](0004-backend-parts-jobs.md) | 백엔드 부품 — PostgreSQL 18, 예약 작업은 BackgroundService + DB 표로 직접, NodaTime | 채택 |
| [0005](0005-auth-identity-cookie.md) | 인증은 ASP.NET Core Identity + 쿠키, 같은 도메인 | 채택 (가입 안 염은 0012) |
| [0006](0006-notifications-push-mail.md) | 알림은 웹 푸시(WebPush + SwPush)와 메일(MailKit SMTP), 업체는 M4(지금 번호로 M5, PLAN 2장) | 채택 |
| [0007](0007-commands-ci-cd.md) | 명령은 C# 파일 스크립트 하나로, CI는 GitHub Actions, 배포는 사람이 시작 | 채택 (`audit` job의 npm 범위는 0020) |
| [0008](0008-home-feed-top-menu.md) | 홈은 한 달 세로 피드(E), 큰 이동은 폰 탭 3개 · PC 위쪽 메뉴(홈 · 구독 · 설정) | 채택 (PC 보조 칸은 0011) |
| [0009](0009-design-night-almanac.md) | 디자인 방향은 "밤하늘의 일력" — 어두운 바탕 · 민트 · 큰 명조 날짜(시안 G1) | 채택 |
| [0010](0010-ui-spartan-native-motion.md) | 화면 재료는 Spartan(brain + helm, 폰 시트는 Drawer), 움직임은 브라우저 기본 기능 | 채택 |
| [0011](0011-pc-home-day-ruler.md) | PC 홈은 오른쪽 보조 칸 대신 왼쪽 날짜 자 + 합계 옆 넘어온 것 + 카테고리 띠, 폰은 얇은 카테고리 막대 | 채택 |
| [0012](0012-accounts-signup-reset.md) | 계정 기능을 정석대로 — 가입 · 메일 확인 · 비밀번호 찾기 · 탈퇴, 가입은 서버 설정으로 켜고 끔. 2단계 · 패스키는 S, 소셜 로그인은 L | 채택 (로그인 아이디는 0013) |
| [0013](0013-login-id-find-id.md) | 로그인은 메일이 아니라 아이디로, 아이디를 잊으면 가입한 메일로 보내 준다 | 채택 (확인 전 메일에 안 보냄은 0015) |
| [0014](0014-account-api-handwritten.md) | 계정 API는 `MapIdentityApi` 없이 직접 짜고, 메일은 대기 줄로 보낸다. 첫 계정은 가입을 잠깐 열어 만든다 | 채택 (횟수 제한 범위 · 수치는 0018) |
| [0015](0015-recovery-unconfirmed-reset-token.md) | 확인 전 계정도 찾기 메일을 받는다. 재설정 링크는 1시간, 성공하면 메일 확인 · 잠금 해제 | 채택 |
| [0016](0016-change-password-email.md) | 비밀번호 · 메일 바꾸기는 지금 비밀번호 + 로그인 잠금, 새 메일은 확인 대기 칸, 확정하면 다른 기기 끊기, 바뀌면 안내 메일 | 채택 |
| [0017](0017-delete-account.md) | 탈퇴는 `POST delete-account` + 비밀번호 · 잠금, 바로 지우고 그 주소로 안내 메일, 백업 버튼은 M5, 남는 행은 DB 목록으로 테스트 | 채택 |
| [0018](0018-rate-limits.md) | 요청 횟수 제한 — IP · 사용자 기준 토큰 버킷 3정책 + 받는 주소 제한(조용히), 429 + Retry-After, 수치는 설정 · 상태는 메모리 | 채택 |
| [0019](0019-theme-css-system-red-fonts.md) | G1 테마 — Spartan 변수에 꽂고 어둡게는 CSS 미디어 쿼리, 빨강은 오류 · 되돌릴 수 없는 버튼에만, 글꼴은 npm 조각 | 채택 |
| [0020](0020-openapi-build-time-orval.md) | OpenAPI 문서는 빌드할 때 만들어 커밋(`server/openapi/`), 이름은 `WithName` · 태그는 묶음마다, Orval `httpClient` 모드로 `web/src/app/api/` | 채택 |
| [0021](0021-account-screens-signal-forms-session.md) | 계정 화면 — Signal Forms, 세션 하나 · 가드 둘 · 401 인터셉터, 오류 문구는 서버 것을 그대로, 시트는 폰 Drawer · PC Dialog | 채택 |
| [0022](0022-password-12-chars.md) | 비밀번호는 12 ~ 128자 + 특수문자 1자 이상(15자에서 내림, 2단계 인증 전까지) | 채택 |
