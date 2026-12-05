# 0020. OpenAPI 문서는 빌드할 때 만들어 커밋하고, Orval은 그 파일에서 `AuthService`를 만든다

- 상태: 채택
- 날짜: 2026-12-05

## 맥락
[0003](0003-frontend-angular.md)은 API 클라이언트를 Orval로 만들기로 했고, [0007](0007-commands-ci-cd.md) `contract` job은 "다시 생성해서 다르면 실패"다. 만들기 전에 개발 서버의 `/openapi/v1.json`을 열어 보니:

- `operationId`가 하나도 없다 — Orval이 주소로 이름을 지어 `postApiAuthConfirmEmailResend()`처럼 된다.
- 태그가 엔드포인트 클래스 이름이다(`SignupEndpoints` … 7개) — 서비스도 7개로 쪼개진다.
- 문서는 OpenAPI **3.2.0**이다(.NET 11 기본값, MS Learn 2026-12-03판).

0003을 전제로 두지 않고 "생성기가 필요한가 · Orval이 맞나"부터 다시 따졌다(사용자 요청 2026-12-05).

## 결정
(사용자 확정 2026-12-05)
- **생성기를 쓴다, Orval 8.51.0**: 지금은 엔드포인트 16개지만 M3 ~ M5에 구독 · 결제 · 설정 · 푸시 · 통계가 붙고, 기기 세 대를 오가며 혼자 하므로 서버 · 프론트 타입이 어긋나는 걸 CI가 잡는 값이 크다.
- **이름은 서버에서**: 엔드포인트마다 `.WithName("Login")` → `operationId` → `login()`. 동사로 시작하고 같은 일은 같은 동사(`Resend…` · `Confirm…`). 주소가 일과 어긋나는 셋은 이름으로 단계를 보인다(`/email` → `RequestEmailChange`, `/email/resend` → `ResendEmailChange`, `/change-email` → `ConfirmEmailChange`).
- **태그는 묶음에 하나**: `/api/auth` 묶음에 `.WithTags("Auth")` → `AuthService` 하나. 다음 묶음도 묶음마다 태그 하나.
- **문서는 빌드할 때 만들어 커밋**: `Microsoft.Extensions.ApiDescription.Server` 11.0.0(`PrivateAssets=all`) + `.csproj` `OpenApiDocumentsDirectory` → `server/openapi/DejaDue.Api.json`. 서버 · DB를 띄우지 않고 생성하고, API가 바뀌면 PR diff에 보인다.
- **Orval 설정**(`web/orval.config.ts`): `client: 'angular'`(기본 `httpClient` 모드 — 계정 화면은 POST 폼이 대부분이고 `me`는 가드에서 Observable로 쓴다), `mode: 'tags-split'`, 출력 `web/src/app/api/`(손으로 고치지 않음), `clean: true`, `formatter: 'prettier'`(8.x 이름 — `prettier: true`는 옛 이름). 명령은 `npm run api`.
- **`provideHttpClient()`만**: Angular 22.3은 기본 백엔드가 이미 `FetchBackend`다(소스 — 옛 방식은 `withXhr()`). `withFetch()`는 넣지 않는다.
- **겪음**(2026-12-05):
  - Orval이 OpenAPI 3.2를 읽었다 — 3.1로 낮출 필요가 없다.
  - 문서 생성이 빌드에 약 0.55초 더한다(끔 0.85 ~ 0.98초 / 켬 1.40 ~ 1.59초). 생성 중 앱 로그 · 예외는 없었다(메일 발송기가 뜨지 않는다).
  - 다시 빌드 · 다시 생성해도 문서 · 클라이언트가 같다(해시 동일), 줄바꿈 LF, Prettier 통과.
  - 생성 파일 17개(`auth/auth.service.ts` 메서드 16개 · `model/` 14 · `index.ts`)가 `tsconfig.app.json`에 들어가고 `tsc --noEmit`(TS 6.0.3 strict) 오류 0. `ng build` · `ng test` 2/2.

## 검토한 대안
- **생성기 없이 손으로 서비스**: 16개면 할 만하지만 엔드포인트가 늘수록 서버와 어긋나는 걸 사람이 챙겨야 한다.
- **ng-openapi-gen 1.1.0**: 의존성 8개로 가볍다(Orval은 생성기 전부를 끌고 와 26개 — 개발용이라 앱에는 안 실린다). 하지만 OpenAPI 3.0 · 3.1까지라 서버를 낮춰야 하고, `httpResource`(signal 읽기) 출력이 없다.
- **Orval 설정에서 주소로 이름 짓기(`operationName`)**: 서버를 안 고치지만 규칙을 하나 더 외워야 하고 GET · POST `/signup`처럼 겹치는 걸 따로 다뤄야 한다. Scalar 화면에도 이름이 안 보인다.
- **개발 서버 URL에서 읽기**: 패키지가 하나 줄지만 생성할 때마다 서버를 띄워야 하고, CI에서 서버 · DB를 올려야 한다.
- **생성 코드를 시험하는 테스트(`HttpTestingController`)**: Orval을 시험하는 셈이다. 컴파일은 `tsc`, 실제 서버와 맞는지는 계정 화면이 진짜로 부를 때 본다.
- **오류 응답(400 · 401 · 429)을 문서에 다 적기**: Orval Angular 출력은 오류 타입을 쓰지 않는다(`HttpClient`가 던진다). 오류는 인터셉터 · 폼에서 Problem Details 하나로 다룬다.

## 감수할 것
- `HttpValidationProblemDetails.status`가 `number | string | null`로 나온다(.NET 11이 정수를 숫자 모양 문자열도 받게 적는다). 오류 처리에서 숫자로 받는다.
- `confirm-email` · `change-email`은 문서에 400이 빠져 있다(결과 타입을 적지 않은 엔드포인트). 위 이유로 지금은 안 막힌다.
- `@spartan-ng/cli` · Orval이 개발 의존성으로 `npm audit` 경고 11건을 남긴다(0019). **CI `audit` job은 `npm audit --omit=dev`로** 앱에 실리는 쪽만 본다 — 0007 표의 `npm audit`을 그대로 쓰면 늘 실패한다(사전 검증에서 발견).
- 서버 빌드가 문서를 다시 쓰므로, 엔드포인트를 고친 뒤 `npm run api`를 잊으면 CI `contract`가 잡는다.
