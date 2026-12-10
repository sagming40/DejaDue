# 아키텍처

> **코드가 어떻게 나뉘고 요청이 어떻게 흐르는지, 인증, API 계약, 개발 환경**을 적는 문서다.
> 무엇을 저장하는지는 [DATA_MODEL.md](DATA_MODEL.md), 화면은 [DESIGN.md](DESIGN.md), 부품을 고른 이유는 [decisions/](decisions/README.md) 0002 ~ 0007, 진행 상황은 [PLAN.md](PLAN.md).

아직 코드가 없어서 이 문서는 M2를 시작할 때의 약속이다. 엔드포인트 목록은 적지 않는다 — 서버가 내는 OpenAPI 문서가 원본이고(0004), 여기에는 모든 엔드포인트가 지키는 규칙만 둔다. 2026-12-02에 사용자가 확정했다. 코드를 쓰기 전의 약속이라, 개발하다 걸리는 것이 나오면 그때 묻고 고친다.

## 1. 한눈에

```mermaid
flowchart LR
    subgraph 브라우저["브라우저 (폰 · PC)"]
        spa["Angular SPA"]
        sw["서비스 워커<br/>캐시 · 푸시 받기"]
    end
    subgraph 서버["ASP.NET Core (프로세스 하나)"]
        static["빌드한 SPA 파일"]
        api["/api — HTTP API"]
        jobs["예약 작업 3개<br/>회차 · 알림 · 환율"]
    end
    db[("PostgreSQL 18")]
    fx["수출입은행 환율 API"]
    push["브라우저 푸시 서비스"]
    smtp["메일 업체 (SMTP)"]

    spa -- "쿠키 + JSON" --> api
    spa -. "처음 한 번" .-> static
    api --> db
    jobs --> db
    jobs --> fx
    jobs --> push
    jobs --> smtp
    push -. "알림" .-> sw
```

- **프로세스는 하나다.** ASP.NET Core가 API, 빌드한 프론트 파일, 예약 작업을 모두 맡는다. 같은 도메인이라 CORS가 없고 쿠키 인증이 단순하다(0005). 혼자 쓰는 앱이라 나눌 이유가 없다.
- **돈 계산은 서버만 한다.** 합계 · 환산 · 월 환산 · 다음 결제일은 서버가 계산해서 내려 주고, 프론트는 받은 값을 보여 준다. 같은 규칙이 두 언어에 따로 있으면 어긋난다. 예외는 구독 폼의 "다음 결제일 3회 미리보기" 하나 — 이것도 서버에 물어서 받는다.

## 2. 저장소 구조

M2에서 만들 때의 모양이다. 생성기가 만드는 이름에 따라 달라질 수 있다.

| 어디 | 무엇 |
|---|---|
| `server/` | ASP.NET Core 솔루션 — API 프로젝트 하나와 테스트 프로젝트 하나. `server/openapi/DejaDue.Api.json`은 빌드가 쓰는 OpenAPI 문서(커밋, 0020) |
| `web/` | Angular 앱. 서버 OpenAPI 문서에서 Orval이 만든 API 클라이언트는 `web/src/app/api/`에 두고 손으로 고치지 않는다 — `npm run api`로 다시 만든다(0003 · 0020) |
| `scripts/` | C# 파일 스크립트 — DB 띄우기 · 개발 서버 · 테스트 · 클라이언트 생성 · 배포(0007) |
| `compose.yaml` | 개발용 PostgreSQL |
| `docs/` | 이 문서들 |

**서버 안** — 계층(Controllers · Services · Repositories)이 아니라 **기능 폴더**로 나눈다: 구독 · 결제 회차 · 환율 · 알림 · 설정 · 인증. 기능 하나를 볼 때 파일이 한곳에 모여 있다.
- **계산은 DB를 모르는 코드로 떼어 둔다.** 결제일 · 가격 찾기 · 상태 읽기 · 환율 환산(DATA_MODEL 3장)은 입력을 받아 값을 돌려주는 함수다. DB 없이 빠르게 테스트하고, API · 예약 작업 · 미리보기가 같은 함수를 부른다.
- **Repository 층은 따로 두지 않는다.** SubLog의 Repository가 하던 일은 EF Core `DbContext`가 이미 한다. 소유자 조건처럼 빠뜨리면 안 되는 것만 한곳에 모은다(4장).
- **시간은 주입한다.** "지금"을 코드가 직접 읽지 않고 시계를 받아 쓴다(NodaTime `IClock`). 테스트에서 시계를 돌려 말일 · 자정 · 서버가 쉬었다 켜진 경우를 재현한다.

**프론트 안**(`web/src/app/`) — 화면은 기능 폴더, 공용은 따로([decisions/0021](decisions/0021-account-screens-signal-forms-session.md)):
- `core/auth/` — 세션(`/me` 결과를 signal로 들고 있고 처음 한 번만 부른다) · 가드 두 개(로그인 필요 · 로그인했으면 홈으로) · 401 인터셉터 · Problem Details 읽기(`status` · `title` · `errors` · `Retry-After`).
- `account/` 로그인 전 화면 8개, `settings/` 설정 · 계정(시트 · 대화상자의 폼은 컴포넌트 하나씩), `home/` · 뒤로 구독 화면들. 주소마다 `loadComponent`로 필요할 때 불러온다.
- `api/` Orval이 만든 클라이언트(손대지 않음, 0020). helm 부품은 `web/libs/ui/`(Spartan 생성기 기본 경로, `@spartan-ng/helm/*`로 가져온다).

## 3. 화면 경로

DESIGN 2장의 이동을 주소로 옮긴 것이다. 폰 · PC가 같다.

| 주소 | 화면 |
|---|---|
| `/login` | 로그인 |
| `/signup` | 회원가입(가입이 닫혀 있으면 안내만) |
| `/signup/sent` | "확인 메일을 보냈어요" — 다시 보내기 |
| `/confirm-email` | 메일의 확인 링크가 여는 곳(링크의 토큰을 서버에 보내고 결과를 보인다) |
| `/find-id` | 아이디 찾기(가입한 메일로 보내 줌) |
| `/forgot-password` · `/reset-password` | 비밀번호 찾기 · 메일 링크가 여는 재설정 |
| `/change-email` | 새 메일 주소의 확인 링크가 여는 곳(로그인 없이 열린다, 5장) |
| `/` | 홈 — 이번 달 피드. `?month=2026-11`로 다른 달 |
| `/subscriptions` | 구독 목록 |
| `/subscriptions/new` · `/subscriptions/:id/edit` | 구독 추가 · 수정 폼 |
| `/subscriptions/:id` | 구독 상세 |
| `/settings` | 설정 |
| `/settings/categories` · `/settings/payment-methods` · `/settings/backup` | 설정 아래 |
| `/settings/account` | 계정 — 메일 주소 바꾸기 · 비밀번호 바꾸기 · 다른 기기 로그아웃 · 탈퇴 |

- 시트 · 대화상자는 주소가 없다. 뒤로 가기로 닫히게 할지는 화면 재료를 고를 때 정한다.
- 예외는 알림에서 들어오는 길이다: `/?month=2026-11&confirm=<회차 ID>`가 그 달 피드와 확인 시트를 같이 연다. 며칠 전 알림은 아직 회차가 없으므로 `/subscriptions/:id`로 보낸다.
- 로그인하지 않은 채 어느 주소로 오든 `/login?returnUrl=<오려던 주소>`로 보내고, 로그인하면 그 주소로 돌려보낸다. `returnUrl`은 `/`로 시작하고 `//`로 시작하지 않을 때만 따르고 아니면 홈 — 밖으로 내보내는 링크가 되지 않게(사전 검증에서 발견). 링크의 `userId` · `code` · `returnUrl`은 `withComponentInputBinding()`으로 화면의 `input()`에 들어온다. 예외는 계정 화면 일곱(`/login` · `/signup` · `/signup/sent` · `/confirm-email` · `/find-id` · `/forgot-password` · `/reset-password`)이고, 로그인한 채 이 주소로 오면 홈으로 보낸다. 메일 링크가 여는 `/confirm-email` · `/reset-password`는 로그인해도 연다 — 메일을 바꾸는 중일 수 있고, 재설정 링크는 1시간짜리라 잃으면 다시 받아야 한다(2026-12-10 사용자와 정함).
- 서버는 `/api`로 시작하지 않는 모든 주소에 SPA의 `index.html`을 준다. 새로고침해도 화면이 뜬다.

## 4. API 계약

모든 엔드포인트가 지키는 규칙이다. 목록 · 모양은 OpenAPI 문서(`server/openapi/DejaDue.Api.json` · 개발 서버의 Scalar 화면)에서 본다. 엔드포인트마다 `.WithName("동사…")`(→ Orval 메서드 이름), 묶음마다 `.WithTags("…")`(→ 서비스 하나)를 붙인다(0020).

- **주소**: 모두 `/api` 아래. 자원 묶음은 인증 · 내 설정 · 구독(가격 이력 포함) · 피드(달 단위) · 결제 회차(확인 · 건너뜀 · 되돌리기) · 카테고리 · 결제수단 · 푸시 기기 · 백업 · 상태 확인.
- **모양**: JSON, 이름은 camelCase. 날짜만 있는 값은 `2026-12-31`, 시각은 UTC ISO 8601(`2026-12-16T00:12:00Z`), 통화는 ISO 4217 세 글자. 금액은 숫자로 보내되 프론트는 더하거나 곱하지 않는다(1장).
- **인증**: 로그인 · 로그아웃 · 가입 · 메일 확인 · 확인 메일 다시 보내기 · 아이디 찾기 · 비밀번호 찾기 · 재설정 · 메일 변경 확정 · 상태 확인만 열려 있고 나머지는 쿠키가 있어야 한다. 없으면 **401**. `/api` 묶음에 `RequireAuthorization()`을 걸고 열린 엔드포인트마다 `AllowAnonymous()`를 붙인다 — 묶음에 `AllowAnonymous()`를 걸면 안에서 되돌릴 수 없다. 401은 "로그인 안 됨" 뜻으로만 쓴다(프론트 인터셉터가 `/login`으로 보낸다).
- **CSRF**: 다른 사이트에서 시작된 쓰기 요청은 **403**("허용되지 않은 요청입니다."). 5장 끝.
- **소유자**: 모든 조회 · 수정에 로그인한 사용자 조건이 걸린다. 남의 ID로 요청하면 있는지조차 알려 주지 않고 **404**다. 요청 본문에 든 카테고리 · 결제수단 ID가 남의 것이어도 404(DATA_MODEL 5장).
- **검증 실패**: **400**, 어느 칸이 왜 틀렸는지 칸 이름별로 돌려준다. 프론트는 그 문구를 칸 아래에 붙인다.
- **동시 편집**: 고칠 수 있는 자원은 응답에 `version`이 있고, 수정 요청은 읽었을 때의 `version`을 같이 보낸다. 그 사이 바뀌었으면 **409**(DATA_MODEL 4장).
- **오류 모양**: 모든 4xx · 5xx는 Problem Details(RFC 9457) 한 가지 모양이다. ASP.NET Core 기본 기능(`AddProblemDetails` · `UseExceptionHandler` · `UseStatusCodePages`)을 쓴다 — 없는 주소 404 · 예외 500이 `application/problem+json`으로 나오는 것을 M2에서 겪음. 5xx는 내부 메시지를 내보내지 않는다. 사용자가 읽는 문구는 `title`(400 · 403 · 409 · 429) 또는 `errors`의 칸별 문장이고 모두 합쇼체 한국어다 — 화면은 이 문장을 그대로 보인다. `errors`가 있는 400(`ValidationProblem`)의 `title`은 ASP.NET Core 기본 문장이라 보이지 않는다(0021).
- **같은 요청을 두 번 보내도 안전하게**: 회차 확인 · 건너뜀 · 되돌리기는 "이 상태로 만든다"는 뜻이라 두 번 눌러도 결과가 같다. 버전이 달라졌으면 409로 알린다.
- **목록은 나누지 않는다.** 구독은 수십 개, 피드는 달 단위라 페이지가 필요 없다. 구독 상세의 결제 기록만 "더 보기"로 끊는다.

## 5. 인증 흐름

ASP.NET Core Identity + HttpOnly 쿠키(0005), 계정 기능은 [decisions/0012](decisions/0012-accounts-signup-reset.md), 아이디 로그인은 [0013](decisions/0013-login-id-find-id.md).

1. 앱이 뜨면 "나는 누구인가"를 한 번 묻는다(가드가 세션의 첫 `/me`를 기다린다 — 결과는 기억해 다시 부르지 않는다). 401이면 비로그인으로 정하고 `/login`.
2. 로그인하면 서버가 쿠키를 심는다. JavaScript는 쿠키를 읽지 못한다.
3. 그 뒤 모든 요청에 브라우저가 쿠키를 붙인다. 어느 요청이든 401이 오면(만료 · 다른 기기에서 비밀번호 변경 · 탈퇴) 프론트의 인터셉터가 세션을 비우고 `/login?returnUrl=…`로 보내며 "로그인이 만료되었습니다" 안내를 한 번 보인다. `/me`의 401은 가드가 다루므로 인터셉터는 건너뛴다. 로그인은 성공하면 `/me`를 다시 읽은 **뒤에** 이동하고, 로그아웃 · 탈퇴는 세션을 **먼저** 비운 뒤 `/login`으로 간다 — 순서가 거꾸로면 가드가 되돌려 보낸다(사전 검증에서 발견).
4. 비밀번호를 바꾸거나 재설정하면 다른 기기의 로그인을 끊는다(F-01) — Identity의 보안 스탬프로 한다. 쿠키의 스탬프 검사 간격 기본값이 30분이라 **1분**으로 줄인다(0014). 설정 > 계정의 "다른 기기 로그아웃"도 같은 방법이다.

**계정 흐름**(F-01, 0012) — 모든 계정 엔드포인트를 `UserManager` · `SignInManager`로 직접 짠다. `MapIdentityApi`는 쓰지 않는다([0014](decisions/0014-account-api-handwritten.md)).

| 흐름 | 규칙 |
|---|---|
| 가입 | 서버 설정 `Accounts:SignupOpen`으로 켜고 끈다(개발 켬, 운영 끔). 첫 계정은 가입을 잠깐 열어 만든다(0014). 닫혀 있으면 가입 요청은 거절, `/signup`은 안내만. 열려 있으면 아이디 · 메일 · 비밀번호를 받아 계정을 만들고 확인 메일을 보낸 뒤 `/signup/sent`. 아이디는 영문 소문자 · 숫자 4 ~ 20자, 이미 있으면 "이미 사용 중인 ID입니다.". 비밀번호는 12 ~ 128자에 ASCII 기호 1자 이상([0022](decisions/0022-password-12-chars.md) — NIST 800-63B rev4의 비밀번호 하나 기준 15자보다 짧게, 기호 규칙은 NIST가 막는 조합 규칙이지만 사용자 결정), 공백 · 한글은 기호로 치지 않는다(`SpecialCharPasswordValidator`). 입력 검사는 .NET 내장 검증(`AddValidation`)으로 400, 칸 이름은 camelCase. 응답은 가입 · 메일 중복 모두 202 본문 없음, 닫혀 있으면 403(`GET /api/auth/signup`은 `{ open }`). 비밀번호 규칙을 메일 중복보다 먼저 검사한다 — 거꾸로면 기호 없는 비밀번호가 메일 유무에 따라 400 · 202로 갈려 가입 여부가 샌다. 메일 중복이어도 더미 해시를 한 번 해 응답 시간을 맞춘다(2026-12-03 관찰: 새 가입 0.06 ~ 0.09초, 중복 0.06 ~ 0.08초). 확인 링크는 `App:WebBaseUrl` + `/confirm-email?userId=…&code=…`(토큰은 Base64Url). 메일이 이미 있으면 받은 것처럼 보이고 그 메일로 "이미 가입한 메일이에요 · 아이디 찾기"를 보낸다(메일 가입 여부가 새지 않게) |
| 메일 확인 | 메일의 링크 → `/confirm-email` 화면이 `POST /api/auth/confirm-email`로 `{ userId, code }`를 보낸다 — 링크를 GET으로 바로 처리하지 않는 것은 메일 검사기 · 미리보기가 먼저 열어도 확인되지 않게 하려는 것이다 *(판단)*. 성공은 204. 링크가 틀린 이유(ID 형식 · 없는 계정 · 깨진 code · 남의 code · 만료)는 가르지 않고 400 하나("확인 링크가 올바르지 않거나 만료되었습니다."), 칸이 비면 내장 검증 400. 확인은 보안 스탬프를 바꾸지 않아 만료 전에는 같은 링크를 다시 열어도 204(Identity 소스 `UserManager.ConfirmEmailAsync`, 2026-12-04). 토큰 유효 시간은 기본값 1일(`DataProtectionTokenProviderOptions.TokenLifespan`). 재설정 링크는 따로 1시간이다(0015). 확인 전에는 로그인을 막고 "확인 메일 다시 보내기"를 보인다. 다시 보내기는 `POST /api/auth/confirm-email/resend` `{ userName }` — 로그인 화면 · `/signup/sent`가 아는 것이 ID라서 ID로 받는다(ID가 있는지는 가입 화면이 이미 알려 준다) *(판단)*. 응답은 언제나 202 본문 없음, 계정이 있고 확인 전일 때만 등록된 주소로 새 링크를 보낸다(없는 ID · 확인한 계정은 보내지 않는다). 앞의 링크도 만료 전까지 그대로 쓸 수 있다. 짧은 시간에 여러 번 못 누르게 하는 것은 요청 횟수 제한 차례에 같이 한다 *(판단)* |
| 로그인 · 잠금 | `POST /api/auth/login` `{ userName, password, rememberMe }` → 204 + 쿠키. **아이디** + 비밀번호(메일로는 로그인하지 않는다, ID 대소문자는 가리지 않는다). 없는 ID와 틀린 비밀번호는 같은 400("ID 또는 비밀번호가 올바르지 않습니다."), 빈 칸은 내장 검증 400. 비밀번호가 맞고 메일 확인 전이면 403("메일 확인이 필요합니다.") — `RequireConfirmedEmail`은 끈다: 켜면 Identity가 비밀번호보다 먼저 확인 여부를 봐서 틀린 비밀번호로도 "확인 전"이 샌다(`SignInManager.CheckPasswordSignInCoreAsync`의 `PreSignInCheck`, 2026-12-04 소스). 그래서 `CheckPasswordSignInAsync(lockoutOnFailure: true)`가 통과한 뒤 `EmailConfirmed`를 보고 `SignInAsync`. 연속 실패는 Identity 잠금 5회 · 5분(기본값과 같지만 옵션에 적어 둔다, 0014) — 1 ~ 4번째 실패는 400, 5번째부터 429("로그인 시도가 너무 많습니다. 5분 뒤에 다시 시도해 주세요."), 잠긴 동안은 맞는 비밀번호도 429. 남이 ID로 5분 잠글 수 있는 것은 감수하고 요청 횟수 제한 차례에 다시 본다 *(판단)*. 없는 ID에 더미 해시는 하지 않는다 — ID가 있는지는 가입 화면이 이미 알려 준다 *(판단)* |
| 나 | `GET /api/auth/me` → 200 `{ userName, email }`, 쿠키가 없으면 401. 쿠키는 살아 있는데 계정이 지워졌으면 쿠키를 지우고 401(스탬프 검사 1분 사이의 틈) |
| 로그아웃 | `POST /api/auth/logout` → 언제나 204(쿠키가 없어도). **이 기기의 쿠키만 지운다** — 다른 기기까지 끊는 것은 설정 > 계정의 "다른 기기 로그아웃"(보안 스탬프)이 맡는다. 큰 서비스들처럼 평소 로그아웃과 "전부 끊기"(보안 조치)를 나눈다 — 폰 PWA와 PC를 같이 쓰는데 로그아웃마다 폰까지 다시 로그인하게 하지 않으려는 것이다(2026-12-04 사용자 결정). 쿠키 값이 미리 복사됐다면 그 사본은 만료까지 산다 — 그때 쓰는 것이 "다른 기기 로그아웃" · 비밀번호 바꾸기다. 기기 목록에서 하나씩 끊기는 서버 세션 저장(`ITicketStore`)이 필요해서 하지 않는다 *(판단)*. 이 기기의 푸시 구독은 그대로 둔다 *(판단 — 로그아웃해도 알림은 받고 싶을 수 있다)* |
| 아이디 찾기 | `POST /api/auth/find-id` `{ email }` → 언제나 202 본문 없음, 계정이 있든 없든 같은 화면("메일을 보냈어요"). 계정이 있으면 그 메일로 ID를 보낸다 — **확인 전이어도** 보내고, 그때는 확인 링크를 같은 메일에 넣는다([0015](decisions/0015-recovery-unconfirmed-reset-token.md)) |
| 비밀번호 찾기 | `POST /api/auth/forgot-password` `{ email }` → 언제나 202 본문 없음(**계정이 있든 없든 같은 응답 · 같은 화면** — 계정이 있는지 새지 않게). 계정이 있으면(확인 전이어도, 0015) 재설정 링크 `/reset-password?userId=…&code=…`를 보낸다. ID는 몰라도 된다(목업) |
| 재설정 | `/reset-password` 화면이 `POST /api/auth/reset-password` `{ userId, code, newPassword }` → 204. 링크가 틀렸거나 · 만료 · 이미 썼으면 400 하나("재설정 링크가 올바르지 않거나 만료되었습니다." → 화면 `expired`), 새 비밀번호가 규칙에 안 맞으면 400 `newPassword` — 길이(내장 검증)와 기호(검사기) 오류가 같은 칸으로 모인다(이때는 스탬프가 그대로라 같은 링크를 다시 쓸 수 있다). 링크는 **1시간**(재설정 전용 토큰 공급자, 확인 링크는 1일 그대로, 0015). `ResetPasswordAsync`가 보안 스탬프를 바꿔서 한 번 쓴 링크 · 그 전에 받은 링크는 무효가 되고 다른 기기는 1분 안에 끊긴다(소스 `release/11.0`, 2026-12-04). 성공하면 잠금을 풀고(실패 횟수 0 · 잠금 끝 비움 — 재설정은 스스로 풀지 않는다) 확인 전 메일은 확인한 것으로 한다(0015). 자동 로그인은 하지 않고 로그인 화면으로 |
| 비밀번호 바꾸기 | `POST /api/auth/password` `{ currentPassword, newPassword }` → 204 + 새 쿠키. 지금 비밀번호는 `CheckPasswordSignInAsync(lockoutOnFailure: true)`로 먼저 본다 — `ChangePasswordAsync`는 실패 횟수 · 잠금을 안 건드려서 그대로면 무제한으로 맞혀 볼 수 있다(소스 `release/11.0`, 2026-12-05, [0016](decisions/0016-change-password-email.md)). 틀리면 400 `currentPassword`("현재 비밀번호가 올바르지 않습니다."), 5번째부터 429(로그인과 같은 잠금 · 문구). 새 비밀번호가 규칙에 안 맞으면 400 `newPassword`, 동시 수정은 409. 성공하면 스탬프가 바뀌고 `RefreshSignInAsync`로 이 기기 쿠키를 다시 낸다(로그인 유지 여부 그대로) — 다른 기기는 1분 안에 끊긴다. 그 계정 주소로 "비밀번호가 바뀌었습니다" 안내 메일. 지금과 같은 새 비밀번호도 막지 않는다 *(판단)* |
| 다른 기기 로그아웃 | `POST /api/auth/logout-others` → 204 + 새 쿠키. `UpdateSecurityStampAsync` + `RefreshSignInAsync` — 이 기기는 유지, 다른 기기는 1분 안에 끊긴다. 토큰 안에 스탬프가 들어 있어서 아직 안 쓴 메일 링크(재설정 · 메일 바꾸기)도 무효가 된다(0016) |
| 메일 주소 바꾸기 | 요청: `POST /api/auth/email` `{ newEmail, password }` → 202. 지금 비밀번호 확인은 비밀번호 바꾸기와 같다(400 `password` · 429). 지금 주소와 같으면(정규화해서) 400 `newEmail`("현재 사용 중인 메일 주소입니다."). 새 주소를 `users`의 확인 대기 칸에 두고(스탬프는 그대로) 새 주소로 링크 `/change-email?userId=…&code=…`(`GenerateChangeEmailTokenAsync`, 목적 `ChangeEmail:<새 주소>`, 1일). 새 주소가 다른 계정의 메일이면 같은 202에 그 주소로 "이미 다른 계정에서 쓰는 주소" 안내 — 가입 여부가 새지 않게(0016). 다시 보내기: `POST /api/auth/email/resend` → 언제나 202, 대기 주소가 있으면 같은 규칙으로 다시 보낸다. 확정: `/change-email` 화면이 `POST /api/auth/change-email` `{ userId, code }`(열림 — 폰 메일 앱에서 여는 일이 많다) → 204. 링크가 틀렸거나 · 대기 주소가 없거나 · 토큰이 안 맞으면(만료 · 이미 씀 · 그 뒤 다른 주소를 요청함 · 스탬프가 바뀜) 400 하나("메일 변경 링크가 올바르지 않거나 만료되었습니다."), 그사이 그 주소로 누가 가입했으면 400("다른 계정에서 이미 사용 중인 메일 주소입니다."). `ChangeEmailAsync`가 메일 · 확인 · 스탬프를 바꾸고 대기 칸을 비운다 — 다른 기기는 끊기고, 링크를 연 브라우저가 같은 사용자로 로그인해 있으면 `RefreshSignInAsync`로 유지. **옛 주소로** "로그인 메일이 바뀌었습니다" 안내. 확정 전까지는 옛 주소가 그대로다(아이디 · 비밀번호 찾기 메일도 옛 주소). `GET /api/auth/me`가 `pendingEmail`을 같이 준다. 알림 메일 주소는 설정에서 따로(DATA_MODEL 2장) |
| 탈퇴 | `POST /api/auth/delete-account` `{ password }` → 204, 쿠키 지움([0017](decisions/0017-delete-account.md)). DELETE가 아니라 POST — 본문에 비밀번호를 담는다 *(판단)*. 비밀번호 확인은 비밀번호 바꾸기와 같다(400 `password` · 429). `DeleteAsync` 한 번으로 `users` 행을 지우고 나머지는 DB의 함께 지우기(cascade)가 같은 문장에서 지운다(DATA_MODEL 2장) — 동시 수정이면 409(소스 `UserStore.DeleteAsync`, 2026-12-05). 되돌리기 유예는 없다 *(판단)*. 지운 뒤 그 계정의 메일 주소로 탈퇴 안내(운영은 가입이 닫혀 있어 "다시 가입"은 안내하지 않는다). 다른 기기 쿠키는 스탬프 검사에서 사용자를 못 찾아 1분 안에 끊기고, `CurrentUser`를 쓰는 엔드포인트는 바로 401 — **M3부터 데이터 API도 `CurrentUser`를 거치거나 외래 키 위반을 401로 바꾼다** *(판단)*. 백업 권유 버튼은 백업이 생기는 M5부터. 운영 DB 백업 파일에는 보관 기간 동안 남는다(M6). 테스트는 `user_id` 칸이 있는 모든 표를 DB 목록에서 찾아 남은 행 0건을 보고, `users`를 가리키는 외래 키가 모두 CASCADE인지 본다(`DeleteAccountTests`) |

- 메일은 요청 안에서 보내지 않고 대기 줄(`Channel`)에 넣은 뒤 바로 응답한다. `BackgroundService`가 MailKit으로 보낸다 — 계정이 있든 없든 응답 시간이 같다(0014). 개발 중에는 Mailpit이 받는다(8장).
- 로그인이 필요한 요청은 302가 아니라 401이다 — `/api` 묶음에 `DisableCookieRedirect()`(0014).
- **요청 횟수 제한**([0018](decisions/0018-rate-limits.md)) — 내장 `RateLimiting`, 토큰 버킷, 수치는 설정 `RateLimits` 절, 상태는 메모리:
  - `auth-mail` 가입 · 확인 메일 다시 보내기 · ID 찾기 · 비밀번호 찾기 — IP당 5회, 5분마다 1회 채움.
  - `auth-try` 로그인 · 메일 확인 · 재설정 · 메일 변경 확정 — IP당 10회, 6초마다 1회.
  - `account` 비밀번호 바꾸기 · 다른 기기 로그아웃 · 메일 바꾸기 요청 · 다시 보내기 · 탈퇴 — 로그인 사용자당 5회, 1분마다 1회.
  - 제한 없음: 상태 확인 · `/me` · 로그아웃 · 가입 열림 확인.
  - 넘으면 429 + `Retry-After`, "요청이 너무 많습니다. 잠시 후 다시 시도해 주세요." — 엔드포인트는 돌지 않는다(기본값 503을 바꾼다).
  - **받는 주소 제한**: 요청으로 나가는 메일(가입 확인 · ID 안내 · 재설정 · 새 주소 확인 · "이미 사용 중" 안내)은 같은 주소로 1분에 1통 · 하루 10통, 넘으면 응답은 그대로 202에 메일만 안 보낸다(가입 여부가 새지 않게). 보안 안내(비밀번호 · 메일 변경 완료 · 탈퇴)는 제한하지 않는다 *(판단)*.
  - IP 칸: IPv4 그대로, IPv6는 /64, IPv4-mapped는 IPv4, 없으면 한 칸 *(판단)*. 테스트 호스트는 IP가 비어 있어 기본 테스트 앱은 수치를 크게 두고, 제한 테스트만 작은 수치 + 시험용 IP로 본다.
  - 남이 ID로 5분 잠그는 것은 IP 제한 안이라 막지 못한다 — 감수, 패스키 · 2단계(S)에서 다시 본다 *(판단)*.
- **쿠키**: Identity 앱 쿠키 하나만 붙인다(`AddAuthentication(IdentityConstants.ApplicationScheme).AddApplicationCookie()` — 보안 스탬프 검사가 같이 걸린다. 2단계 인증 쿠키는 M7). HttpOnly 그대로, SameSite **Strict**(SPA는 연 뒤 같은 출처로 API를 부른다 — 메일 링크로 들어와도 첫 HTML만 쿠키 없이 받는다), Secure **Always**, 수명 14일 · 쓰면 연장(기본값 그대로). "이 기기에서 로그인 유지"를 끄면 만료 없는 세션 쿠키. 개발 `http://localhost`에서도 Secure 쿠키가 저장되고 다시 붙는다 — **겪음**(2026-12-05, 4200 프록시 경유 브라우저 `fetch`): 로그인 204 → `/me` 200, `document.cookie`는 빈 값(HttpOnly), 로그아웃 204 → `/me` 401. 응답 쿠키는 `path=/; secure; samesite=strict; httponly`. 브라우저 POST가 CSRF를 통과했다(같은 프록시로 `Sec-Fetch-Site: same-site`를 보내면 403). 테스트 호스트는 `https://localhost`로 부른다 — 테스트 client는 Secure 쿠키를 http로 돌려보내지 않는다.
- **CSRF**: .NET 11 `WebApplication`이 자동으로 붙이는 `CsrfProtectionMiddleware`에 맡긴다. 판정(`DefaultCsrfProtection`): 안전한 메서드는 통과 → `Sec-Fetch-Site`가 `same-origin` · `none`이면 통과 → CORS 정책이 자격 증명과 함께 허용한 출처면 통과 → 그 밖의 `Sec-Fetch-Site`(`cross-site` · `same-site`)는 거부 → 헤더가 없으면 `Origin` vs 요청의 scheme + Host → 둘 다 없으면(브라우저가 아님) 통과. 미들웨어는 엔드포인트에 `IAntiforgeryMetadata`(`RequiresValidation`)가 있을 때만 돌고, 판정을 `IAntiforgeryValidationFeature`에 **기록만** 한다(미니멀 API가 스스로 거부하는 것은 폼을 읽을 때뿐). 그래서 `/api` 묶음에 `RequireAntiforgeryTokenAttribute`를 붙이고, 묶음 엔드포인트 필터가 판정이 거짓이면 403을 낸다(소스 `release/11.0`, 2026-12-04). 토큰 방식(Angular `XSRF-TOKEN`)보다 코드가 적고, `sagming.com`의 다른 하위 주소(`same-site`)와 본문 없는 로그아웃도 막는다.
  - **지킬 것**: CORS를 붙이지 않는다 — `AllowCredentials()` 정책이 허용한 출처는 CSRF 판정도 통과한다. 설정 `DisableCsrfProtection=true` 하나로 판정 전체가 꺼지니 넣지 않는다(테스트의 cross-site 403이 잡는다).
  - **겪음**(2026-12-04 개발 서버 curl): `Sec-Fetch-Site: cross-site` · `same-site` · `Origin: http://evil.test` 403, 헤더 없음 · `same-origin` · `Origin: http://localhost:5210` 202. 내장 검증 필터가 우리 필터보다 먼저 돌아서 다른 사이트 요청이라도 본문이 틀리면 400이 먼저 나온다 — 둘 다 아무 일도 일어나지 않아 그대로 둔다.
  - 리버스 프록시 뒤에서 `Origin` vs Host 비교(옛 브라우저용)가 Host · scheme 전달에 기대는 것은 M6에서 확인한다.

## 6. 예약 작업

`BackgroundService` 셋이 API와 같은 프로세스에서 돈다(0004). 무엇을 믿고 도는지는 DATA_MODEL 4장.

| 작업 | 언제 | 한 번에 하는 일 |
|---|---|---|
| 회차 만들기 | 10분마다 | 구독마다 "어디까지 만들었나" 다음 날부터 사용자 시간대의 오늘까지 |
| 알림 | 1분마다 | 보내는 시각이 지난 사용자의 알림을 쌓고, 대기 줄을 보낸다 |
| 환율 | 시작할 때와 매일 12:10(한국 시각) | 오늘 것이 없으면 받는다. 못 받으면 1시간 뒤 다시, 그날 3번까지 |

- **홈 피드를 열 때도 회차 만들기를 부른다.** 자정이 지나 폰을 열었는데 작업이 아직 안 돌았어도 오늘 회차가 보인다. 같은 함수이고 유일 제약이 있어서 작업과 겹쳐도 한 번만 생긴다.
- **작업은 서로 기다리지 않는다.** 하나가 죽어도 나머지는 돌고, 죽은 작업은 다음 주기에 다시 시작한다. 오류는 로그로 남긴다.
- **알림 재시도**: 실패하면 1분 · 5분 · 30분 · 2시간 뒤 다시, 5번째에 실패로 닫는다. 결제일이 지난 알림은 재시도하지 않는다.
- **여러 인스턴스**: 지금은 하나만 띄운다. 그래도 알림 줄은 `FOR UPDATE SKIP LOCKED`로 집어서, 실수로 둘이 떠도 같은 알림이 두 번 나가지 않게 한다(0004).
- **환율 키가 파기됐을 때**(`result 3`, REQUIREMENTS 5장): 관리자에게 메일을 한 번 보내고 그날은 더 부르지 않는다.

## 7. 오프라인 · PWA

- 서비스 워커(`@angular/service-worker`)가 앱 파일을 캐시해서 오프라인에서도 화면이 뜬다. 최근에 본 API 응답을 얼마나 캐시할지는 M5에서 정한다(0003).
- 오프라인이면 화면 위에 띠를 띄우고 쓰기 버튼을 막는다(F-11). 서버에 닿지 않으면 쓰기 요청을 쌓아 두지 않는다 — 오프라인 입력은 L(F-19)이다.
- 웹 푸시는 서비스 워커가 받아 알림을 띄우고, 누르면 3장의 주소를 연다(0006).
- 서비스 워커 · 푸시 · Secure 쿠키는 HTTPS에서만 된다. 개발 중 `localhost`는 예외로 취급된다 *(M5에서 실제 폰으로 확인)*.

## 8. 개발 환경

| 무엇 | 주소 | 비고 |
|---|---|---|
| PostgreSQL 18 (Docker) | `localhost:5442` | 볼륨은 `/var/lib/postgresql`(CLAUDE.md 함정) |
| ASP.NET Core API | `http://localhost:5210` | Scalar 화면도 여기 |
| Angular 개발 서버 | `http://localhost:4200` | `/api`를 5210으로 넘기는 프록시 — 브라우저에는 같은 출처로 보인다(0005) |
| Mailpit (Docker) | SMTP `localhost:1025` · 웹 `http://localhost:8025` | 개발 중 가입 확인 · 비밀번호 찾기 메일을 받는 곳(0012). 포트는 Mailpit 기본값(저장소 README) |

- **5442인 이유**: 5432는 세 기기 모두 Windows 서비스 PostgreSQL이 쓴다. 다른 프로젝트가 PlayLedger 5434 · pc-buildcheck 5438 · Itinerail 5440이다(2026-12-02 회사 PC의 저장소들과 CLAUDE.md에서 확인. cbt-journal 포트는 이 기기에 저장소가 없어 못 봤다 — 겹치면 바꾼다).
- 5210 · 4200 · 1025 · 8025는 2026-12-02 회사 PC에서 듣고 있는 프로세스가 없었다.
- 개발용 비밀값은 저장소 밖에 둔다 — 서버가 읽는 것(연결 문자열 · VAPID 키 · 환율 키 · SMTP)은 `dotnet user-secrets`, Compose가 읽는 DB 비밀번호는 루트 `.env`(`.env.example`이 틀). 둘의 비밀번호는 같은 값이다.
- 테스트는 Testcontainers가 PostgreSQL을 따로 띄워서 개발 DB를 건드리지 않는다(0004). Docker Desktop이 켜져 있어야 한다.
- 자주 치는 명령은 `scripts/`의 C# 파일 스크립트로 묶는다(0007).

## 9. 배포

M6에서 정한다(0007). 지금 정해진 것만 적는다.

- 이미지는 하나다 — ASP.NET Core가 빌드한 SPA까지 담는다. 서버에는 앱 컨테이너와 PostgreSQL이 뜬다.
- CI가 main의 이미지를 GHCR에 올리고, 배포는 사람이 스크립트로 시작한다.
- 주소는 `sagming.com`의 하위 주소, Cloudflare는 DNS만(회색 구름) — 개인 결제 기록이라 프록시를 켜지 않는다(전역 INFRA).
- HTTPS 인증서 · 리버스 프록시 · 백업 · 작은 서버의 GC 설정(0002)은 M6.

## 10. 뒤로 미룬 것

| 무엇 | 언제 |
|---|---|
| `user_settings` 표, NodaTime | M3 |
| 복합 외래 키 · 행 버전의 EF Core 설정, NodaTime의 JSON · EF Core 설정 | M3 |
| 차트 도구 | M4 |
| 서비스 워커의 API 캐시 범위, 메일 업체, 실제 폰에서 푸시 | M5 |
| 서버 · 인증서 · 백업, DataProtection 키 두는 곳(컨테이너를 다시 띄워도 메일 확인 · 재설정 링크 · 로그인 쿠키가 살아 있게), 리버스 프록시의 Host · scheme 전달(5장 CSRF), 요청 IP 전달(`ForwardedHeaders` — 믿을 프록시만, 안 하면 횟수 제한이 모든 사용자를 한 칸으로 센다, 0018) | M6 |
