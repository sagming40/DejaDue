# 개발 일지

> 겪은 일 · 막힌 일 · 그때 배운 것을 적는다. **최신이 위.**
> 진행 상황은 [PLAN.md](PLAN.md), 결정의 이유는 [decisions/](decisions/README.md).

## 현재 상태
| 항목 | 내용 |
|---|---|
| 단계 | M2 · 뼈대 + 계정 (M1 ✅ 2026-12-02) |
| 진행 중 | M2 — PLAN M2 작업 8개 중 6개 끝. 계정 화면 🔄: 로그인 · 가입 · 가입 보냄 · 메일 확인 · 찾기 둘 · 재설정 끝. 남은 화면: 메일 변경 · 설정 > 계정 |
| 다음에 할 일 | 설정 > 계정(메일 변경 · 비밀번호 변경 시트 · 탈퇴 대화상자) → `/change-email` → 테스트 · 브라우저 확인 → README 첫 문단. 남은 것: 가입 닫힌 화면 · 실제 폰 확인 · 초기 묶음 예산(567.69 kB > 500) · 열린 질문 "확인 안 된 계정을 지울지" |
| 기기별로 할 일 | 회사 PC: `git pull`(2026-12-10 집 PC에서 브랜치 `ccr-2f440475-6vbaht`를 main에 합침). 새 의존성은 없다. 처음이면 `web/`에서 `npm ci`, `npm install -g @angular/cli@22.3.0`, `dotnet tool restore`(노트북 · 집 PC는 됨). 그 뒤로는 루트에서 `dotnet scripts/dev.cs` 한 줄. `dotnet test`는 Docker Desktop이 켜져 있어야 한다 |

---

## 2026-12-10 (1) · 브랜치 합치기 · 재설정 링크는 로그인해도 열기 · 실제 서버로 계정 흐름 확인 (집 PC)

### 한 일
- **폰 세션 브랜치 `ccr-2f440475-6vbaht`를 main에 합침**(fast-forward, 12-08 커밋 10개) → push, 로컬 · 원격 브랜치 지움. 폰(클라우드 세션)은 main이 아니라 자기 브랜치에 커밋한다는 것을 CLAUDE.md "함정"에 적음.
- **DEVLOG 꼬인 곳 바로잡음** — 12-08 (4) "막힌 것" 문장 안에 옛 머리말 · 현재 상태 표 사본이 끼어 있었다. 문서를 고친 스크립트의 `replace` 바꿀 글에 `$``가 있어 "일치한 곳 앞 글 전체"로 바뀐 것으로 보인다 *(판단)*. 배운 것: JS `replace`로 문서를 고칠 때 `$`가 든 글은 `split/join`을 쓴다.
- **열린 질문 둘 답함**(사용자) — ① 재설정 링크 유효 시간: 이미 0015에서 1시간으로 정했고 서버 · 메일 문구에 들어가 있었다. 질문은 ARCHITECTURE의 옛 문장("재설정 차례에 정한다")을 보고 생긴 것이라 그 문장만 고침. ② 로그인한 채 재설정 링크를 열면 홈으로 튕김 → **가드를 뺀다**. `/reset-password`를 로그인 전 묶음에서 메일 링크 묶음(`/confirm-email` 옆)으로 옮김(사용자가 침). ARCHITECTURE 6장 · DESIGN 3장에 규칙.
- **실제 서버 · Mailpit으로 계정 흐름 한 줄**(겪음, 시험 계정은 개발 DB에 남음): 가입 → `/signup/sent`(들어올 때 "(51초)") → 60초 뒤 다시 보내기 → "확인 메일을 다시 보냈습니다." · 메일 2통 → 링크 → "메일 확인이 끝났습니다" · [로그인]. 비밀번호 찾기: 가입 안 한 주소도 같은 보냄 화면 · 메일 0통, 가입한 주소 → "비밀번호 재설정" 메일("링크는 1시간 동안 사용 가능합니다"). **로그인한 채(`/me` 200) 재설정 링크 → 폼이 열림**(바꾸기 전에는 홈으로) → 204 → `/login` + "비밀번호를 변경했습니다…". 이 기기 쿠키는 바로 뒤 `/me` 200, 65초 뒤 401(스탬프 1분). 쓴 링크를 다시 내면 "링크가 만료되었습니다". 옛 비밀번호 로그인 400, 새 비밀번호 로그인 → 홈. ID 찾기 메일 "가입한 ID는 tester1210입니다." `ng build` 통과(567.69 kB) · Prettier 통과.

### 막힌 것
- **집 PC에 `dotnet-ef`가 복원돼 있지 않았다** — `dev.cs`가 "MIGRATION 실패". 기록은 "집 PC는 됨"이었다. `dotnet tool restore`(저장소 도구 목록 그대로, 새 의존성 아님)로 해결. 그때 "dotnet-ef 11.0.1이 있다"는 안내가 떴다 — 올릴지는 따로.
- **ID 찾기 메일이 안 옴**(겪음) — 원인: 받는 주소 제한(0018)은 메일 종류를 가리지 않고 같은 주소 1분 1통이다. 확인 메일 다시 보내기 직후 ID 찾기를 눌러 조용히 버려졌다. 화면의 60초는 화면마다 따로 세서 화면은 "보냈습니다". 설계대로라 그대로 두고, 1분 뒤 다시 하니 왔다 *(판단: 실제로는 드문 순서)*.
- 새 비밀번호 로그인 직후 `/me`가 401로 보였다 — 로그인 요청이 2초 안에 안 끝난 상태에서 물은 것(확인 스크립트 순서 문제). 다시 보니 로그인돼 있었다.

### 이번 세션 커밋
- `0cfabda` docs: DEVLOG 꼬인 곳 · CLAUDE.md 함정
- `28c03a7` feat(web): /reset-password는 로그인해도 연다 + 문서(ARCHITECTURE · DESIGN · DEVLOG · PLAN)

### 다음에 할 일
- 설정 > 계정 → 메일 변경 · 비밀번호 변경 시트 · 탈퇴 대화상자 → `/change-email`.

---

## 2026-12-08 (4) · `/reset-password` · 새 비밀번호 규칙 한 곳으로 (클라우드 세션)

### 한 일
- **새 비밀번호 규칙을 `core/auth/password-rules.ts`로** — 가입 화면에 있던 필수 · 12 ~ 128자 · 특수문자 · 확인 칸 비교를 `newPasswordRules(password, confirm)` 하나로 옮기고 가입이 그것을 부른다(DESIGN "새 비밀번호를 정하는 세 곳을 맞춘다"). 인자 타입은 `SchemaPath<string, SchemaPathRules.Supported, PathKind.Child>` — 폼 안의 칸은 Child 경로다.
- **`/reset-password`**(사용자가 폰이라 요청으로 Claude) — `userId` · `code`는 `input()`, 비었으면 `computed`로 바로 만료 화면("링크가 만료되었습니다" · "비밀번호 찾기를 다시 해 주세요." · [다시 받기] → `/forgot-password`). 서버 400에 `newPassword` 칸 오류가 있으면 폼에 남기고(서버가 스탬프를 안 바꿔 같은 링크를 다시 쓸 수 있다), 그 밖의 400은 만료 화면, 연결 안 됨 · 5xx · 429는 폼 위 알림(429는 버튼에 남은 초). 204면 `session.clear(password-reset)` → `/login`.
- **확인**(API는 Playwright로 흉내): 값 없음 · `code`만 없음 → 만료 화면 · 요청 0번, 빈 칸 · 특수문자 없음 · 확인 불일치 → 칸 문장 · 요청 0번, 서버 규칙 400 → 칸 아래 서버 문장, 429(`Retry-After: 30`) → "(30초)" + 알림, 연결 끊김 → 알림 · 폼 그대로, 204 → `/login` + "비밀번호를 변경했습니다. 새 비밀번호로 로그인해 주세요."(새로고침하면 사라짐), 서버 링크 오류 400 → 만료 화면 → [다시 받기] `/forgot-password`. **가입 화면 회귀**: `abcdefghijkl` → 특수문자 문장, 다른 확인값 → 불일치 문장. 폰 390px. `tsc` 0 · `ng test` 1/1 · `ng build` 통과(567.69 kB) · Prettier 통과.

### 막힌 것
- 확인 스크립트에서 특수문자 오류 문장이 안 보이는 것처럼 나옴 — 장식 줄("$20.00")을 거르려고 `$`가 든 줄을 빼는 필터가 "특수문자(!@#$ 등)…"까지 지웠다. 요소를 직접 읽으니 `text-destructive`로 문장이 있었다. 배운 것: 결과를 거르는 필터가 찾는 문장까지 거를 수 있다 — 이상하면 요소를 직접 읽는다.

### 열린 질문
- **재설정 링크 유효 시간** — 지금 Identity 기본 1일(확인 메일과 같은 부품). ARCHITECTURE 5장이 "재설정 차례에 정한다"고 미뤄 둔 것. 서버 일이라 사용자와 정한다.
- **로그인한 채 재설정 링크를 열면** `guestGuard`가 홈으로 보내 링크를 잃는다(예: 폰은 로그인돼 있고 PC에서 비밀번호 찾기). 설정 > 계정의 비밀번호 변경으로 대신할 수 있어 그대로 둘지, `/confirm-email`처럼 가드를 뺄지.

### 이번 세션 커밋
- `0cfa287` feat(web): /reset-password · password-rules

### 다음에 할 일
- 위 열린 질문 둘.
- 설정 > 계정 → 메일 변경 · 비밀번호 변경 시트 · 탈퇴 대화상자 → `/change-email`.

---

## 2026-12-08 (3) · ID 찾기 · 비밀번호 찾기 — 한 틀 `recovery-mail` (클라우드 세션)

### 한 일
- **ID 찾기 · 비밀번호 찾기**(사용자가 폰이라 요청으로 Claude) — 두 화면은 문구 · API만 달라 `account/recovery-mail` 하나에 `kind` 입력(`id | password`)으로 나누고, `find-id` · `forgot-password`는 그것을 담기만 한다(주소 · 라우트는 그대로). 폼(Signal Forms, 칸 문장은 서버 `RecoveryRequest`와 같게) → 202면 같은 화면이 "메일을 보냈습니다"로 바뀜(주소 굵게 · [로그인으로] · [다시 보내기] · "메일 주소 다시 입력"). 문구는 와이어(`mobile/ForgotPassword`)를 합쇼체로, DESIGN 3장에 적음.
- **확인**(API는 Playwright로 흉내, 시계 빨리 감기): 빈 칸 · `x@` → 칸 문장 · **요청 0번**, 정상 → `/api/auth/find-id` `{"email":"me@example.com"}` · 보냄 화면 · "다시 보내기 (60초)", +61초 다시 보내기 → "메일을 다시 보냈습니다.", 주소 다시 입력 → 칸에 주소가 남음, 비밀번호 찾기: 429(`Retry-After: 120`) → "링크 받기 (120초)" + 서버 문장, 서버 400(칸 오류) → 칸 아래 문장, 다른 주소로 → `/api/auth/forgot-password`. 폰 390px 넘침 없음. `tsc` 0 · `ng test` 1/1 · `ng build` 통과(567.69 kB) · Prettier 통과.

### 막힌 것
- **주소를 고쳐도 60초 막힘**(겪음) — 증상: "메일 주소 다시 입력"으로 오타를 고쳤는데 [ID 받기 (60초)]. 원인: 타이머 하나로 "같은 주소 1분 1통"(0018)과 429를 같이 막았다. 해결: 타이머를 둘로 — 보낸 주소에만 거는 60초, 어느 주소든 막는 429. 남은 초는 `computed`로 "지금 칸의 주소 = 보낸 주소"일 때만 60초를 센다. 브라우저: 다른 주소 → 바로 누를 수 있음, 같은 주소로 되돌리면 다시 "(60초)".
- 서버 400(칸 오류)을 받은 뒤 같은 값으로 다시 누르면 아무 일도 없음 — Signal Forms가 서버 오류를 값이 바뀔 때까지 칸에 붙여 둬서 폼이 invalid. 서버가 거절한 값을 그대로 다시 보내지 않으니 맞는 동작이라 둠(확인 스크립트가 같은 값으로 눌러서 처음에 실패로 보였다).

### 이번 세션 커밋
- `1de52ce` feat(web): ID 찾기 · 비밀번호 찾기

### 다음에 할 일
- PC에서 실제 서버로 찾기 두 메일(Mailpit) — 없는 주소도 같은 화면인지.
- `/reset-password` — 새 비밀번호 · 확인, 링크 오류 → "링크가 만료되었습니다" · [다시 받기], 성공 → `/login` + 한 번 안내.

---

## 2026-12-08 (2) · `/confirm-email` · 한국어 낱말 단위 줄바꿈 (클라우드 세션)

### 한 일
- **`break-keep`**(사용자 확정, 요청으로 Claude) — `styles.css` `body`에 `word-break: keep-all`. 화면에서 계산값 `keep-all`, `/signup/sent` 안내 문장이 "않으면" 앞에서 끊긴다. DESIGN 4장 "줄바꿈".
- **`/confirm-email`**(사용자가 폰이라 요청으로 Claude) — `userId` · `code`는 `input()`(링크 쿼리)이라 constructor가 아니라 `ngOnInit`에서 읽는다. 상태 넷: 확인 중(`role="status"`) → 끝("메일 확인이 끝났습니다" · 로그인 안 했으면 "이제 로그인할 수 있습니다." + [로그인], 했으면 [홈으로]) / 링크 오류(서버 문장 + "로그인하면 확인 메일을 다시 받을 수 있습니다." + [로그인으로]) / 그 밖 실패(오류 알림 + [다시 시도]). 가드가 없는 주소라 로그인 여부는 `session.load()`로 직접 묻고, 성공을 보이기 전에 그것을 기다린다([로그인]이 잠깐 보였다 바뀌지 않게). DESIGN 3장에 실패 제목 · 다시 시도 *(판단)*.
- **확인**(API는 Playwright로 흉내): 성공 비로그인 → [로그인], 성공 + `/me` 200 → [홈으로], 서버 400 → 링크 오류 문장, 칸 오류 400(영어 `title`) → 같은 한국어 문장, 링크 값 없음 → **요청 0번**으로 링크 오류, 연결 끊김 → "서버에 연결할 수 없습니다…" + [다시 시도] → 누르면 두 번째 요청 · 성공, 500 → "일시적인 오류…". 폰 390px. `tsc` 0 · `ng test` 1/1 · `ng build` 통과(초기 묶음 567.69 kB, 앞과 같음) · Prettier 통과.

### 막힌 것
- 확인 스크립트가 "확인하고 있습니다…"에서 멈춘 것처럼 보임(겪음) — 원인은 화면이 아니라 시험 쪽: "그 문장이 없어질 때까지 기다리기"가 앱이 그리기 전 빈 화면에서 바로 통과했다. 결과 제목(`h1`)이 나타나기를 기다리게 바꾸니 모두 맞음. 배운 것: "없어지길 기다리기"는 처음부터 없을 때도 통과한다 — 나타날 것을 기다린다.

### 이번 세션 커밋
- `33e3eda` feat(web): /confirm-email · break-keep

### 다음에 할 일
- PC에서 실제 서버로 가입 → 보냄 화면 → Mailpit 링크 → 확인 끝까지 한 줄로.
- ID 찾기 · 비밀번호 찾기(둘 다 "메일을 보냈습니다" 한 문장 · 60초 막기).

---

## 2026-12-08 (1) · `/signup/sent` — 다시 보내기 60초부터, 이동 상태는 새로고침에 남음 (클라우드 세션)

### 한 일
- **사전 검증에서 둘 발견**(문서 먼저 고침, `598ef7b`):
  - 가입하면서 확인 메일이 방금 나갔는데, 1분 안에 같은 주소로 다시 보내면 서버는 **조용히 안 보내고 202**(0018) → 화면이 "다시 보냈습니다"라고 하고 메일은 안 간다. 들어올 때부터 다시 보내기를 60초 막는다(DESIGN 3장).
  - "새로고침하면 주소가 없다"(DESIGN · 0021)는 틀림 — router 22.3 `initialNavigation`이 `location.getState()`(=`history.state`)를 꺼내 `navigationId` · `ɵrouterPageId`를 뺀 나머지를 `extras.state`로 다시 넘긴다(`_router-chunk.mjs` 소스). 주소가 없는 것은 주소를 직접 열 때뿐. DESIGN 3장 · 0021 "감수할 것"을 바로잡음.
- **`/signup/sent`**(사용자가 폰이라 요청으로 Claude) — `router.currentNavigation()?.extras.state`에서 두 칸이 문자열일 때만 받음(`getCurrentNavigation()`은 20.2부터 deprecated), 메일 주소 굵게 · `break-all`, 다시 보내기(outline) · `role="status"` 결과 문장 · 오류 알림 · 아래 "로그인으로" 링크 *(판단)*. 주소를 모르면 "로그인하면 확인 메일을 다시 받을 수 있습니다." + [로그인으로].
- **확인**(이 컨테이너엔 .NET · DB가 없어 API는 Playwright `route`로 흉내, 시계는 `page.clock`): 가입 → `/signup/sent` 버튼 "다시 보내기 (60초)" 막힘 → +30초 "(30초)" → +61초 풀림 → 누름: 요청 본문 `{"userName":"tester01"}` · "확인 메일을 다시 보냈습니다." · 다시 60초 → 429(`Retry-After: 90`) → "(90초)" + 서버 문장 알림. **새로고침 · 뒤로 → 앞으로에도 주소가 남음**(소스 읽은 것과 같음). 새 탭에서 주소 직접 → 로그인 안내. 폰 390px 가로 넘침 없음(scrollWidth 390). `tsc` 0 · `ng test` 1/1 · `ng build` 통과 · Prettier 통과.
- 확인하다 고친 것: 성공 뒤 429가 나면 "다시 보냈습니다"와 오류가 같이 보임 → 누를 때 성공 문장을 먼저 지운다.

### 막힌 것
- 이 컨테이너의 npm 10.9로 `npm ci`가 "Missing: chokidar@5.0.0 from lock file"로 실패 — 잠금 파일은 `packageManager` npm 11.12.1이 만든 것. `npx npm@11 ci`로 됨. 기기에서는 npm 11이라 상관없다.
- `ng build`가 초기 묶음 예산 500 kB를 넘었다는 경고(567.8 kB) — 이번 변경 전 커밋도 567.73 kB라 이번 것이 아니다. 화면 조각은 `loadComponent`라 초기 묶음에 안 들어간다. 언제부터 넘었는지 · 예산을 올릴지 줄일지는 나중에.

### 열린 질문
- 한국어 줄바꿈이 낱말 가운데서 끊긴다("않 / 으면") — 전역 `word-break: keep-all`(Tailwind `break-keep`)을 둘지. 가입 · 로그인 화면도 같다.
- 새로고침하면 60초 막기가 다시 처음부터 — 그대로 둠 *(판단: 넘쳐도 기다리는 쪽이 안전)*.

### 이번 세션 커밋
- `598ef7b` docs: /signup/sent — 들어올 때 60초 막기, 이동 상태는 새로고침에 남음(바로잡음)
- `baef8fc` feat(web): /signup/sent

### 다음에 할 일
- PC에서 `git pull` 뒤 실제 서버로 `/signup/sent` 한 번(Mailpit에 두 번째 메일이 오는지).
- `/confirm-email` — "확인하고 있습니다…" → 성공 · 실패, 로그인해 있으면 [홈으로].

---

## 2026-12-06 (1) · 로그인 · 가입 화면 — 시안 I, 비밀번호 12자, 로그인 전 틀 (집 PC)

### 한 일
- **로그인 화면 첫 구현**(사용자 타이핑) — helm switch(`ng g @spartan-ng/cli:ui switch`, `NG_VALUE_ACCESSOR`라 `[formField]`에 바로 붙음), `core/auth/cooldown.ts`(끝나는 시각 기준 n초), 로그인 폼(400 알림 · 칸 오류, 403 확인 안내 + 다시 보내기, 429, `safeReturnUrl`). 브라우저(시험 계정 2개, 끝난 뒤 지움): 빈 칸 → 칸 오류 둘, 틀린 비밀번호 400 → 알림, 확인 전 403 → 다시 보내기 202 · "다시 보내기 (59초)", 성공 204 → `/settings`(returnUrl), 5번 틀림 → 429 문장. 확인 못 함: 한 번 안내 세 문장, `Retry-After`가 있는 429의 버튼 막기.
- **로그인 화면 조사 · 시안** — [research/login-screens.md](research/login-screens.md): 구독 관리 웹앱 소스(Wallos 등) · web.dev 지침 · OTT 5곳(넷플릭스 · 왓챠 · 티빙 · 웨이브 · 디즈니+, 사용자 화면 포함). 시안 A ~ H([mockups/AuthStyles.html](mockups/AuthStyles.html)) → 사용자가 "C 두 칸 + D 카드 없이 + H 비밀번호 찾기 자리"를 골라 **시안 I**, 폰 여백(좌우 24 · 칸 사이 20 · 피드와 폼 사이 32) · PC 폼 칸(456 · 좌우 48)을 넓혀 확정. 문구 셋 확정(DESIGN 3장).
- **비밀번호 15자 → 12자 + 특수문자** → [decisions/0022](decisions/0022-password-12-chars.md). 서버 네 곳(사용자 타이핑) + 경계 테스트(11자 400 · 12자 202), `dotnet test` 97/97.
- **로그인을 시안 I로**(사용자 타이핑, 마무리는 사용자 요청으로 Claude) — 새 `account/auth-layout`(PC 왼쪽 소개 칸 · 폰 위 띠, 예시 결제 줄은 `aria-hidden`), 카드 빼기, 비밀번호 찾기는 라벨 줄 오른쪽(누름 높이 43.5px), 밝게 `--input` `#858fa0` → `#7a8496`(바탕 위 3.33 · 입력칸 안 3.51). 큰 문장 "돌아오는 결제일을 먼저 알려 드립니다" 사용자 확정.
- **가입 화면**(사용자 타이핑) — 가입 상태를 먼저 묻고 닫혔으면 안내만, 칸 검사 문장은 서버와 같게, 안내 자리에 오류가 대신 들어감, 202면 `/signup/sent`에 `{ userName, email }`을 이동 상태로. 브라우저 1280×800: 빈 칸 → 칸마다 문장, `AB` / `x@` / `abcdefghijkl` / 다른 확인값 → 네 칸 서버와 같은 문장, 정상 → POST 202 · `history.state` · Mailpit "DejaDue 가입 확인" 1통, 같은 ID → "이미 사용 중인 ID입니다."(시험 계정 지움). 확인 못 함: 가입이 닫힌 화면(서버 설정을 바꿔야 함).
- **사용자가 화면에서 짚은 것 둘**(Claude가 고침) — 넓은 화면(2000px)에서 왼쪽 내용이 왼쪽에 붙어 가운데가 빔 → 안쪽 440px 칸을 가운데로(325 / 440 / 325). 토글 손잡이가 튀어나와 보임 → 손잡이 14px · 트랙 `p-px`, 켬 · 끔 둘 다 사방 2px.

### [설계]
- 로그인 박스(카드)는 빼기로 — 두 칸이 이미 면을 나누고, 폰에서 카드가 셋 겹치고, 칸 둘짜리 폼은 묶을 필요가 없다 *(판단)*. 대신 밝게 입력칸 테두리를 진하게.
- 2단계 인증 · 패스키는 S(F-23, M7)라 비밀번호 하나가 계정을 지킨다 — 그래서 8자가 아니라 12자. 특수문자 규칙은 NIST가 권하지 않는 조합 규칙인 줄 알고 남김(사용자).
- 가입 폼의 비밀번호 확인 칸은 비어 있으면 "일치하지 않습니다"로 — 새 문구를 만들지 않으려고.

### 막힌 것
- **Tailwind 확장의 클래스 제안이 이 테마와 다름**(겪음) — 증상: VS Code가 `rounded-[4px]` → `rounded-lg`를 권해 바꿨더니 로고 네모가 동그라미. 원인: 이 테마의 `rounded-lg`는 `--radius` 12px에서 계산돼 실제 12px(브라우저에서 잼). 해결: `rounded-[4px]`로 되돌림, 경고는 남김. 배운 것: 클래스 제안은 브라우저 계산값으로 확인하고 따른다.
- `dotnet test`가 MSB3026으로 실패(겪음) — 개발 서버(`dotnet scripts/dev.cs`)가 `DejaDue.Api.exe`를 잡고 있었다. 테스트 전에 개발 서버를 끈다.
- 토글 위치를 클릭 직후 재면 끈 상태에서도 손잡이가 오른쪽(15.8px)으로 나옴 — 창이 뒤에 있어 전환 애니메이션이 덜 끝난 값. 프레임을 기다려 다시 재니 1.8px.
- 시안 I 넓은 화면 문제는 목업을 1280 폭에서만 그려서 못 잡았다 — 두 칸 틀은 2000px 폭에서도 본다.

### 이번 세션 커밋
- `34a03e3` feat(web): Spartan helm switch(libs/ui/switch) — 로그인 유지 토글
- `98e6973` feat(web): 로그인 화면 — Signal Forms 폼, 400 · 403 · 429 처리, 확인 메일 다시 보내기, returnUrl · cooldown
- `16bb2ee` docs(mockups): 로그인 · 가입 디자인 시안 A · B · C
- `9155da0` docs(mockups): 로그인 · 가입 시안 D ~ H 더함
- `fcc7bde` docs(research): 로그인 화면 조사
- `1699e62` docs(research): OTT 로그인 화면
- `389828e` docs(research): 넷플릭스 · 디즈니+ 화면 보강
- `c2229a4` docs(mockups): 로그인 · 가입 시안 I
- `9af65d7` docs(mockups): 시안 I 폰 여백 넓힘
- `0054875` docs: 로그인 · 가입 시안 I로 확정
- `878d95e` docs(decisions): 0022 비밀번호 12 ~ 128자 + 특수문자
- `47c2283` feat(server): 비밀번호 최소 12자 — 0022
- `83f24d5` feat(web): 로그인 화면을 시안 I로
- `8e00286` docs(design): 로그인 틀 큰 문장 확정
- `105bffa` feat(web): 가입 화면 · 로그인 틀 다듬기 — 왼쪽 칸 가운데, 토글 손잡이 안쪽으로

### 다음에 할 일
- `/signup/sent` — 이동 상태의 ID · 메일 받기, 새로고침하면 주소 없이 안내(DESIGN 3장), 다시 보내기 60초.
- 가입이 닫힌 화면 확인(서버 설정 `SignupOpen` 끄고), 닫힘 안내 "계정이 있으면 로그인해 주세요."를 "계정이 있으신가요?"와 맞출지 사용자에게.
- 실제 폰 확인(LAN: `ng serve --host 0.0.0.0` + 방화벽 4200).

---

## 2026-12-05 (5) · 주소 뼈대 — 화면 11개 · 가드 묶음 (노트북)

### 한 일
- 노트북 준비가 이미 되어 있음을 봄 — `node_modules`에 helm 의존성, 전역 Angular CLI 22.3.0, `dotnet-ef` 11.0.0. `ng` 첫 실행 때 생긴 `angular.json` `cli.analytics: false`를 커밋(다른 기기에서 다시 묻지 않게).
- **주소 뼈대**(사용자 타이핑 · 생성기, 로그인 묶음 위치 옮기기만 사용자 요청으로 Claude) — `ng g c … --style=none --skip-tests` × 11(`account/` 8 · `home` · `settings` · `settings/account`, 새 파일 22개 모두 LF). `app.routes.ts`: 로그인 묶음(`authGuard`, 홈 · 설정 · 계정) → 로그인 전 묶음(`guestGuard`, 6개) → 메일 링크 둘(가드 없음) → `**` → `''`. 모두 `loadComponent`. `app.html`은 `<router-outlet />`만, `app.ts` · `app.spec.ts`에서 테마 확인용 임시 화면을 걷음. 임시 홈 · 설정에 `RouterLink`.
- 검수에서 잡은 것: `confirm-email` 경로가 `ChangeEmail`을 불러오고 `change-email` 경로가 빠짐(사용자가 화면에서 먼저 봄), `settings.ts`에 `RouterLink`가 없음(빌드 오류 없이 `href`가 안 생김).
- 브라우저 확인(비로그인): `/` · `/abc` → `/login?returnUrl=%2F`, `/settings/account` → `/login?returnUrl=%2Fsettings%2Faccount`, `/confirm-email` · `/change-email` · `/signup/sent`는 그대로. 시험 계정(가입 API → Mailpit 확인 링크 → 브라우저 `fetch` 로그인 204 · `/me` 200)으로: `/login` → `/` "홈 (임시)", 홈 → 설정 → 계정 링크 클릭 이동, 뒤로 가기 `/settings`, `/confirm-email`은 로그인해도 열림. 시험 계정은 탈퇴 API로 지움(204 → `/me` 401). `tsc` 0 · `ng test` 1/1 · `ng build` 504.41 kB · Prettier 통과. → `core/auth` 가드의 브라우저 확인(지난 블록에서 미룬 것)도 이것으로.

### 막힌 것
- **비로그인 `/`가 빈 화면**(겪음) — 증상: `/` · `/abc`가 주소 `/`에서 아무것도 안 그림, 콘솔은 `/me` 401뿐. 라우터 이벤트를 찍으니 `GuardsCheckEnd` → `NavigationEnd`로 끝나고 화면 조각을 안 불러옴, 맞은 경로는 `"" [guestGuard 묶음]`에 자식 없음. 원인: 남은 주소가 비면 `path: ''` 묶음은 맞는 자식이 없어도 맞은 것으로 친다 — 로그인 전 묶음이 앞에 있어 `/`를 잡고, 비로그인이라 `guestGuard`가 통과시킴. 해결: 홈(`''` 자식)이 있는 로그인 묶음을 맨 앞으로(`router.resetConfig`로 순서만 바꿔 먼저 확인), 이유를 주석에. 배운 것: 컴포넌트 없는 `''` 묶음을 여럿 둘 때는 순서가 뜻을 가진다. "맞는 자식이 없으면 건너뛴다"는 내 설명이 틀렸다.
- 개발 서버의 라우터를 콘솔에서 꺼내는 법: Vite가 미리 묶은 `@angular_router.js`를 `import()`해 `ng.getInjector(app-root).get(Router)` — 같은 모듈 인스턴스라 `events`를 구독할 수 있다.

### 이번 세션 커밋
- `b9d3f3d` chore(web): Angular CLI 사용 통계 끔(analytics: false)
- `3b5c98b` feat(web): 주소 뼈대 — 화면 11개 생성, app.routes.ts, 임시 홈 · 설정

### 다음에 할 일
- 로그인 화면 — helm 부품 목록 · Signal Forms 폼 · 오류 문구(`problem.ts`) · 한 번 안내(`takeNotice`) · `returnUrl`(`safeReturnUrl`)을 먼저 보여 준다. 실제 서버와 Orval `AuthService.login()`이 맞는지도 여기서.
- 그다음 가입 → 찾기 · 재설정 → 설정 > 계정 → 테스트(가드 · 라우트 순서 포함) · 브라우저 확인 → README 첫 문단.

---

## 2026-12-05 (4) · 계정 화면 설계 · helm 부품 · 인증 밑바탕 · `scripts/dev.cs` (집 PC)

### 한 일
- **계정 화면 설계 확정** → [decisions/0021](decisions/0021-account-screens-signal-forms-session.md), DESIGN 3장(화면별 규칙 · 문구), ARCHITECTURE 2 · 3 · 4 · 5장(프론트 폴더 · `returnUrl` 검사 · 오류 문구를 보이는 규칙 · 이동 순서). 폼은 Signal Forms(22.0 `@publicApi`), 세션 하나 · 가드 둘 · 401 인터셉터, 오류 문구는 서버 것을 그대로. 문구는 사용자가 고름 — "바꾸다 → 변경하다", 로그인 부제는 와이어 문구 그대로, 가입 닫힘은 "지금은 가입을 받지 않습니다".
- **서버 문구**(사용자 타이핑) — "현재 사용 중인 비밀번호를 입력해 주세요." · "현재 비밀번호가 올바르지 않습니다." · "계정 정보가 변경되었습니다.", "지금은 가입할 수 없습니다."는 그대로. `dotnet test` 95/95.
- **Spartan helm 부품**(사용자가 생성기) — `ng g @spartan-ng/cli:ui` × 11 → `web/libs/ui/` 13개(+ separator · textarea · utils), `components.json`(`libs/ui` · `@spartan-ng/helm` · `vega`). 새 의존성 `class-variance-authority` 0.7 · `@ng-icons/core` · `lucide` 32.5.0. `npm audit --omit=dev` 0.
- **helm 기본값을 DESIGN으로**(사용자 타이핑) — 입력칸 `bg-field` · `h-11`(44px, 사용자 확정 — DESIGN 4장) · `rounded-lg`, 버튼 44px · 12px, 카드 · 대화상자 `rounded-card`, 카드 선 1px, 시트 `bg-card` · `rounded-t-sheet`.
- **`core/auth/`**(사용자 타이핑) — `problem.ts`(Problem Details → 문장 · 칸별 오류 · `Retry-After`, 연결 안 됨 · 5xx 문구 둘로 나눔 — 사용자 확정), `session.ts`(`/me` signal, 처음 한 번만, 한 번 안내), `guards.ts`(로그인 필요 · 로그인 전 화면 · `safeReturnUrl`), `unauthorized.interceptor.ts`. `app.config`에 `withComponentInputBinding` · 인터셉터 · `provideSpartanHlm`. `tsc` 0 · `ng test` 2/2 · `ng build` 501.76 kB(420 → 늘어난 것은 CDK 오버레이로 본다 *(판단, 재 보지 않음)*).
- **`scripts/dev.cs`**(사용자 타이핑 · 0007의 첫 스크립트) — `docker compose up -d --wait` → `dotnet ef database update`(로그는 실패할 때만) → `dotnet run --no-build` + `ng serve`를 자식 프로세스로, 출력에 `[api]` · `[web]`, Ctrl+C 한 번에 둘 다 끔. 사용자 실행: "MIGRATION 최신" → 둘 다 뜸 → Ctrl+C 뒤 `netstat` 5210 · 4200 없음. README "로컬에서 띄우기"에 한 줄.

### [설계]
- 한 번 안내(재설정 · 탈퇴 · 만료)는 라우터 navigation state가 아니라 세션이 들고 있다가 로그인 화면이 꺼낸다 — `history.state`에 남으면 뒤로 가기로 다시 뜬다 *(판단)*.
- `dev.cs`에 마이그레이션 단계를 넣었다 — 서버가 시작할 때 마이그레이션을 돌리지 않아서, 다른 기기에서 pull한 마이그레이션을 잊으면 새 칸을 쓰는 요청에서 DB 오류가 난다. 이미 최신이어도 ef가 서버를 빌드해 6.3초 — 서버 실행을 `--no-build`로 해서 그 빌드를 다시 쓴다.

### 막힌 것
- **`cn`이 우리 글자 크기를 색으로 봄**(겪음) — 증상: `cn('text-sm text-primary-foreground', 'text-body')` → `'text-sm text-body'`, 크기는 안 바뀌고 글자 색이 사라진다. 원인: helm의 `hlm`(= `cn` 0.5.2, tailwind-merge 계열)이 `@theme`에 더한 이름을 모른다. 해결: `createCn({ extend: { classGroups } })`에 글자 크기 7개 · 모서리 3개. 배운 것: Tailwind 테마에 이름을 더하면 클래스 합치기 도구에도 알려야 한다.
- **`npm`을 거치면 끈 뒤 `ng serve`가 남음**(겪음, scratchpad 시험본) — 증상: `npm.cmd`를 바로 띄우면 `web\node_modules\npm\bin\npm-cli.js`를 찾다 죽고, `cmd /c npm start`로 띄우면 `Kill(entireProcessTree)` 뒤에도 node(약 950MB)가 4200을 잡고 남았다. 원인: 중간 껍데기(cmd · npm)가 먼저 사라져 부모 · 자식 연결이 끊긴다 *(판단)*. 해결: `node node_modules/@angular/cli/bin/ng.js serve`로 직접. 배운 것: Windows에서 자식 프로세스를 끌 계획이면 `.cmd` 껍데기를 거치지 않는다.
- 사전 검증에서 발견(설계 때): Android가 ID 첫 글자를 대문자로 바꿔 가입 400 → `autocapitalize="none"`, 와이어 "12자" ↔ 서버 15자 · 기호, `errors`가 있는 400의 `title`은 기본 문장, 확인 링크 실패 화면은 ID가 없어 다시 보낼 수 없음, `/signup/sent` 새로고침, `returnUrl` `//` · `/\`, 로그아웃 · 탈퇴 뒤 세션을 먼저 비우기, 로그인 뒤 `/me`를 먼저 읽기.
- 루트에서 `npx tsc`를 쳐서 npm의 `tsc` 패키지(TypeScript 쪽 사람들이 이름만 맡아 둔 안내용)가 받아짐 — 해 없음. 명령은 어느 폴더에서 치는지 같이 적는다.

### 이번 세션 커밋
- `851291a` docs: 계정 화면 설계 — 0021, DESIGN 3장 문구, ARCHITECTURE
- `ef69fae` docs: DESIGN 로그인 부제는 와이어 문구 그대로
- `0dc53a8` fix(api): 계정 오류 문구 — 현재 (사용 중인) 비밀번호
- `1d85430` feat(web): Spartan helm 부품 13개(libs/ui)
- `7e9e3c6` fix(web): helm 기본값을 DESIGN으로 · hlm에 @theme 이름
- `fafdbd3` feat(web): core/auth — Problem Details · 세션 · 가드 · 401 인터셉터
- `b334b47` feat(scripts): dev.cs
- `d811bc1` feat(scripts): dev.cs에 마이그레이션 적용 단계
- `32b58b0` feat(scripts): dev.cs 마이그레이션 로그는 실패할 때만

### 다음에 할 일
- 노트북: 주소 뼈대 — 화면 11개 `ng g c … --style=none --skip-tests`, `app.routes.ts`(로그인 전 묶음 `guestGuard` · 링크 둘 · 로그인 묶음 `authGuard` · `**`), `app.html`을 `<router-outlet />`만, `app.ts` · `app.spec.ts`에서 임시 화면 걷기, 임시 홈 · 설정에 링크. 확인: 비로그인으로 `/` → `/login?returnUrl=%2F`, `/settings/account` → `returnUrl`, `/confirm-email`은 그대로 열림.
- 그다음 로그인 → 가입 → 찾기 · 재설정 → 설정 > 계정 → 테스트 · 브라우저 확인 → README 첫 문단.

---

## 2026-12-05 (3) · `web/` — Angular 뼈대 · 프록시 · G1 테마 · Orval (집 PC)

### 한 일
- **설치 · 뼈대**(사용자가 침) — `npm install -g @angular/cli@22.3.0`(전역 `ng`는 프로젝트 안 CLI에 넘긴다 — `@angular/cli` `lib/init.js`에서 확인) → `ng new dejadue --directory web --style=tailwind --routing --ssr=false --zoneless --test-runner=vitest --package-manager=npm --skip-git --ai-config=none`. 설치된 것: Angular 22.3.2 · TypeScript 6.0.3(strict는 6.0부터 기본값 — TS 소스) · Tailwind 4.3.5 · Vitest 5.1.2. `ng build` 223.82 kB, `ng test` 2/2. DEVTOOLS.md(전역 · 드라이브 사본) 집 PC 절에 CLI를 적음.
- **VS Code**(사용자 요청으로 Claude) — 루트 `.vscode/settings.json`: TS · HTML · CSS만 저장 시 Prettier, `prettier.requireConfig`로 `.prettierrc`가 있는 `web/`에서만(목업 HTML은 "설정 파일 없음"). 추천 확장에 Vitest · Prettier.
- **`/api` 프록시**(사용자 타이핑) — `web/proxy.conf.json`(`/api` → `http://localhost:5210`, `changeOrigin` 없음) + `angular.json` `serve.options.proxyConfig`. 브라우저(4200)에서 `fetch`: 로그인 204 → `/me` 200 → 로그아웃 204 → `/me` 401, `document.cookie` 빈 값, 응답 쿠키 `secure; samesite=strict; httponly`. 같은 프록시로 `Sec-Fetch-Site: same-site` 로그아웃 403. → ARCHITECTURE 5장의 "Secure 쿠키가 `http://localhost`에서 붙는지"를 겪음으로 바꿈.
- **Spartan · G1 테마**(사용자가 설치 · 생성기 · 타이핑) → [decisions/0019](decisions/0019-theme-css-system-red-fonts.md). `ng g @spartan-ng/cli:init --theme=neutral`이 쓴 `styles.css`의 값을 DESIGN 4장으로 바꾸고(변수 29개 대조 0건 틀림), `dark:`를 `prefers-color-scheme` 미디어 쿼리로 덮고, 빨강 · 글꼴 · `@theme`(모서리 · 글자 크기 7단계 · 카테고리)을 더함. 확인용 임시 화면(`app.html`)에서 잼 — 어둡게 대비 16.53 · 5.81 · 12.12 · 11.72 · 7.08 · 11.2 · 7.08, 밝게 15.67 · 5.61 · 5.22 · 5.43 · 5.81 · 5.22 · 6.57, 글꼴 8조각 188KB, 명조 숫자 `11` · `00` · `88` 모두 36.6px.
- **Orval 클라이언트**(사용자 타이핑 + `WithName` 6개 파일은 사용자 요청으로 Claude) → [decisions/0020](decisions/0020-openapi-build-time-orval.md). 서버: `Microsoft.Extensions.ApiDescription.Server` 11.0.0 · `OpenApiDocumentsDirectory` → `server/openapi/DejaDue.Api.json`(3.2.0, operationId 16개, 태그 `Auth` 하나), 빌드 +0.55초, 다시 빌드해도 해시 같음, `dotnet test` 95/95. 웹: Orval 8.51.0 · `orval.config.ts` · `npm run api` → `AuthService`(메서드 16개) · 모델 14개. `tsc -p tsconfig.app.json --noEmit`(TS 6.0.3 strict) 오류 0, 다시 생성해도 diff 0, `provideHttpClient()`.
- PLAN `web/` 줄 [x].

### [설계]
- 사용자가 전역 "설계 문서는 출발점" 원칙을 다시 짚어 Orval 설계를 0003 · 0007 없이 처음부터 따짐 → `withFetch()` 뺌(Angular 22 기본이 `FetchBackend` — 소스), 생성 코드를 시험하는 `HttpTestingController` 테스트 뺌(Orval을 시험하는 셈 — 실제 서버와 맞는지는 계정 화면에서). 생성기 사용 · Orval(ng-openapi-gen은 3.1까지 · `httpResource` 없음) · 문서 커밋 · `httpClient` 모드는 따져 보고 그대로.
- 테마 전환은 `.dark` 클래스(Spartan 기본) 대신 CSS 미디어 쿼리 — JS · 첫 화면 깜빡임 · M6 CSP 인라인 예외가 없다. 덮어쓰기는 Tailwind `compile`로 먼저 돌려 봄(`.dark\:bg-primary:is(.dark *)` → `@media (prefers-color-scheme: dark)`).
- 빨강은 오류 · 되돌릴 수 없는 버튼에만, 밝게에서 호박색과 가까워(1.21) 오류는 문장 · 아이콘을 같이. `destructive-foreground`는 설계에서 빠뜨렸다가 확인용 화면 코드를 쓰며 발견 — 어둡게 빨강 위 흰 글자 약 2.8.
- 밝게 입력칸 테두리는 바탕 위 2.88 — 입력칸은 면(카드 · 시트) 위에 둔다(DESIGN 4장).
- 사전 검증에서 발견: 0007 CI `audit` job을 `npm audit` 그대로 돌리면 개발 의존성(`@spartan-ng/cli` · Orval의 nx · ts-morph · zod) 경고 11건으로 늘 실패 → `--omit=dev`(앱 쪽 0건). 0020에 적고 0007 README 칸에서 가리킴.

### 막힌 것
- `ng new`가 작업 폴더 파일을 CRLF로 씀(저장소 `.gitattributes`는 `eol=lf`, 커밋본은 LF) → Prettier 검사가 모든 파일에서 경고. 바뀐 내용이 없는 걸 보고 커밋본에서 다시 꺼냄(CRLF 19 → 0). 배운 것: 생성기 뒤에는 `git ls-files --eol`로 작업 폴더를 본다.
- 프록시를 붙였는데 4200 `/api/health`가 `index.html`을 돌려줌 — 개발 서버를 `angular.json`을 고치기 전에 켰다. `angular.json`은 켤 때만 읽는다 → 다시 켬.
- 확인용 화면 코드의 자리 표시 `〔①〕`를 괄호째 침 — 내 표기가 헷갈렸다. 배운 것: 넣을 값은 코드에 바로 넣어 보여 준다. `w-[68px]`도 내가 준 코드 — Tailwind 확장이 `w-17`(4px 단위)을 제안.
- Orval 설정 이름: 8.x는 `formatter: 'prettier'`(내가 처음 말한 `prettier: true`는 옛 이름) — 설치된 `@orval/core` 타입 파일로 확인.

### 이번 세션 커밋
- `a1d9b97` chore(web): Angular 앱 뼈대 — ng new
- `7a7d279` chore: VS Code — web/ 파일만 저장 시 Prettier, 추천 확장
- `3a40da3` chore(web): 개발 서버 /api 프록시(4200 → 5210)
- `fc0d3ac` feat(web): Spartan 설치 · G1 테마
- `df7bea1` feat(web): 테마 확인용 임시 화면
- `de5cc7e` docs: 0019 G1 테마 결정, DESIGN 4장
- `8848c7b` feat(server): OpenAPI 문서를 빌드할 때 server/openapi/에
- `ed42d83` feat(web): Orval 8.51.0 클라이언트
- `cfef6b4` feat(web): provideHttpClient() · docs: 0020

### 다음에 할 일
- 계정 화면 7개 + 설정 > 계정, 로그인 가드 · 401 인터셉터(PLAN M2). 시작 전에 화면 순서 · 쓸 helm 부품 목록을 먼저 보여 준다. 확인용 임시 화면(`app.html`)은 라우터 화면으로 바꾸고 `app.spec.ts`도 같이.
- 실제 서버와 Orval 클라이언트가 맞는지는 로그인 화면이 `AuthService.login()`을 부를 때 본다.
- 계정 화면을 마치면 루트 README 첫 문단도 같이 고친다 — 상태 문장("화면은 아직 없다")과 `docs/PLAN.md` 경로 링크를 링크 텍스트("개발 계획")로(사용자 2026-12-05).
- 노트북 · 회사 PC: `npm install -g @angular/cli@22.3.0`, `web/`에서 `npm ci`.

---

## 2026-12-05 (2) · 탈퇴, 요청 횟수 제한 — 계정 API 끝 (집 PC)

### 한 일
- **탈퇴 설계 확정** → [decisions/0017](decisions/0017-delete-account.md), ARCHITECTURE 5장, DESIGN · 와이어 Account(백업 버튼은 M5), PLAN 뒤 단계 칸. 소스(`release/11.0`): `UserStore.DeleteAsync`는 `Remove` 후 저장, 동시 수정이면 `ConcurrencyFailure` · 스탬프는 안 바꿈, 스탬프 검사기는 사용자가 없으면 쿠키 거절.
- **탈퇴 ①**(사용자 타이핑) — `POST /api/auth/delete-account` `{ password }`: 비밀번호 + 잠금 → `DeleteAsync`(나머지는 DB cascade) → 이 기기 쿠키 지움 → "DejaDue 탈퇴 완료 안내". 개발 서버: 비로그인 401 · 빈 본문 400 `password` · 틀린 비번 400 · cross-site 403 · 탈퇴 204(`Set-Cookie` 1970 만료) · 같은 쿠키로 다시 401 · 폰 `/me` 401 · 로그인 400 · 탈퇴 전 재설정 링크 400 · 안내 메일 · 같은 ID · 메일로 다시 가입 202(새 userId).
- **탈퇴 ②** 테스트 12건 → 82/82. 남는 행은 `information_schema`에서 `user_id` 칸이 있는 표를 모두 세고(Identity 표 3개에 행을 하나씩 넣어 두고), `pg_constraint`로 `users`를 가리키는 외래 키가 모두 CASCADE인지 본다 — M3 표가 늘어도 테스트를 안 고친다. 검수에서 EF1002(보간 문자열을 `SqlQueryRaw`에 바로) → 문자열을 변수로 먼저 만들어 해결. 일부러 잠금 끄기 + `SignOutAsync` 빼기 → 2건 실패.
- **메일 문구 정리**(사용자) — 주체 높임 '-시-'를 뺌: "없으시다면" → "없다면", "않으셨다면" → "않았다면", "가입하신" → "가입한", "바꾸지" → "변경하지". 탈퇴 메일 둘째 문단은 후보 A("…다른 서비스가 있다면 해당 비밀번호도 변경할 것을 권장합니다.")로.
- **요청 횟수 제한 설계 확정** → [decisions/0018](decisions/0018-rate-limits.md), ARCHITECTURE 5 · 8장, DESIGN(메일 보내는 버튼 60초). 소스: 거절 기본 503, 정책은 엔드포인트 표시 하나만 읽음, 토큰 버킷은 `RetryAfter`를 줌, 자동 미들웨어는 라우팅 → 인증 → 권한 → CSRF → `Program.cs` 순, 테스트 호스트는 IP를 비워 둠.
- **횟수 제한 ①**(사용자 타이핑 + 엔드포인트 표시 13곳은 사용자 요청으로 Claude) — `RateLimitOptions`(appsettings `RateLimits`) · `RateLimitPolicies`(auth-mail · auth-try IP, account 사용자, IPv6 /64 · IPv4-mapped → IPv4), 429 + `Retry-After` + "요청이 너무 많습니다. 잠시 후 다시 시도해 주세요."(사용자 확정). 테스트 앱은 Limit 100000 → 82/82 그대로. 개발 서버: 비밀번호 찾기 6번째 429 `Retry-After: 300`, 같은 정책인 ID 찾기도 429(정책 + IP마다 통 하나 — 메일 보내는 엔드포인트 넷이 IP당 5회를 같이 씀), 로그인 11번째 429 `Retry-After: 6`, `/me` · health 그대로.
- **횟수 제한 ②**(사용자 타이핑) — `MailThrottle`(1분 토큰 버킷 + 하루 고정 윈도를 `CreateChained`) · `MailQueue.EnqueueRequested`, 요청 메일 8곳만, 보안 안내 3곳은 `Enqueue` 그대로. 검수: 가입 경합 경로(55줄) 한 곳이 빠짐 · 파일 이름 `MailThrottles.cs` → 고침. 개발 서버: 가입 → 바로 다시 보내기 → 대문자 주소로 비밀번호 찾기 모두 202, Mailpit은 가입 확인 1통 · 재설정 0통, 로그 2줄(제목만).
- **횟수 제한 ③** 테스트 13건(`TestIpStartupFilter` — 시험용 헤더로 요청 IP, 테스트마다 작은 수치의 앱) → **95/95**, 빌드 경고 0. 일부러 받는 주소 제한 끄기 · /64 지우기 빼기 · forgot-password 정책 빼기 → 6건 실패. 검수: 파일 이름 `TestlpStartupFilter`(소문자 l) → 고침.

### [설계]
- 탈퇴는 `POST` — 본문에 비밀번호, DELETE 본문은 규격상 의미가 없다. ID 따라 치기는 없음, 백업 버튼은 백업이 생기는 M5부터. M3부터 데이터 API는 `CurrentUser`를 거치거나 외래 키 위반을 401로(다른 기기 쿠키 1분 틈) *(판단)*.
- 받는 주소 제한은 **조용히** — 429를 주면 그 주소로 최근 메일이 갔다는 것, 곧 가입 여부가 샌다. 보안 안내는 제한하지 않는다 *(판단)*.
- 사전 검증에서 발견: 테스트 호스트는 IP가 비어 82건이 한 칸으로 세인다 → 기본 테스트 앱은 수치를 크게, 제한 테스트만 작은 수치 + 시험용 IP. 기존 다시 보내기 테스트(같은 주소 두 통)도 받는 주소 제한에 걸린다 → 기본 앱에서는 Recipient도 크게.
- "메일이 안 갔다"는 다른 주소로 한 통 더 보내고 그게 온 뒤 센다 — 메일 줄이 순서대로라 기다려 보기보다 빠르고 흔들리지 않는다.
- 감수: 남이 ID로 5분 잠그는 것(IP 제한 안), 가입 직후 1분 안의 비밀번호 찾기는 받는 주소 제한에 걸린다(칸이 메일 종류가 아니라 주소), 서버를 다시 켜면 카운트 0. 리버스 프록시 뒤 `ForwardedHeaders`는 M6.

### 막힌 것
- 망가뜨리기 확인에서 `sed`로 `if` 줄을 바꿨더니 다음 줄 `else`만 남아 빌드가 깨짐 → `if (… || true)`로 바꿔 다시 돌림. 배운 것: 망가뜨릴 때는 문법을 유지하는 식으로.

### 이번 세션 커밋
- `3bac273` docs: 탈퇴 설계(0017 · ARCHITECTURE 5장)
- `7aae029` feat(server): 탈퇴 — POST /api/auth/delete-account
- `546cf82` docs: 요청 횟수 제한 설계(0018 · ARCHITECTURE 5 · 8장)
- `8e3d4e9` feat(server): 요청 횟수 제한 — auth-mail · auth-try · account 토큰 버킷 정책, 429 + Retry-After
- `2934edf` feat(server): 받는 주소 제한 — 요청 메일은 같은 주소로 1분 1통 · 하루 10통
- `b43b66e` test(server): 요청 횟수 제한 테스트 13건

### 다음에 할 일
- `web/` 시작: Angular CLI 설치 · `ng new`(TypeScript 6.0) 전에 받을 도구 · 의존성 목록과 이유를 먼저 보여 준다(사용자가 직접 설치). `/api` 프록시 · Tailwind · Spartan(G1 테마) · Orval이 TS 6.0 · Angular 22와 맞는지.
- 열린 질문: 확인 안 된 계정을 지울지(언제 · 몇 일 뒤).
- 남은 메일 문구(사용자 선택): "사용중입니다. 변경할 수 없습니다." 띄어쓰기, "ID/비밀번호" vs "ID · 비밀번호".

---

## 2026-12-05 (1) · 찾기 · 재설정, 비밀번호 · 메일 바꾸기 · 다른 기기 로그아웃 (집 PC)

### 한 일
- **찾기 · 재설정 ①**(사용자 타이핑) — `PasswordResetTokenProvider`(1시간, 이름 `PasswordReset`) · `AccountLinks`(Base64Url · 링크 읽기), 확인 · 메일 코드가 도우미를 씀. 관찰: `dotnet test` 30/30 그대로. 재설정 토큰이 새 공급자로 만들어지는지는 임시 테스트로 확인하고 지움.
- **찾기 · 재설정 ②**(사용자 타이핑) — `find-id` · `forgot-password`(언제나 202) · `reset-password`(204, 틀린 링크 400 "재설정 링크가 올바르지 않거나 만료되었습니다.", 비밀번호 규칙 오류는 `newPassword` 키). 성공하면 잠금 해제 · 메일 확인. 검수에서 잡은 것: 빌드 오류 3개(record 매개변수 소문자 · 괄호 위치 · `StartWith`), 확인 링크 만들 때 재설정 토큰을 쓰던 버그, 경로 오타 `/reset-pasword`, 안 쓰는 using(`Identity.Data`의 `ResetPasswordRequest`와 이름 충돌). 메일 끝 문구는 "…요청한 적이 없으시다면 이 메일을 무시해 주세요."로 맞춤(사용자).
- **찾기 · 재설정 ③** 테스트 14건 → `dotnet test` 44/44.
- **비밀번호 · 메일 바꾸기 · 다른 기기 로그아웃 설계 확정** → [decisions/0016](decisions/0016-change-password-email.md), ARCHITECTURE 3 · 4 · 5장, DATA_MODEL(확인 대기 메일), DESIGN · 와이어 Account(메일 시트에 지금 비밀번호).
- **① 비밀번호 바꾸기 · 다른 기기 로그아웃**(사용자 타이핑) — `AccountProblems`(429 잠김 · 400 지금 비밀번호 틀림 · 409 그사이 바뀜) · `CurrentUser` · `PasswordEndpoints`. 지금 비밀번호는 `CheckPasswordSignInAsync(lockoutOnFailure: true)`로 먼저 본 뒤 `ChangePasswordAsync`, 이 기기는 `RefreshSignInAsync`로 유지, 바뀌면 안내 메일. 테스트 11건 → 55/55.
- **② 메일 바꾸기**(사용자 타이핑) — `users.pending_email` 마이그레이션 `AddPendingEmail`(사용자가 `dotnet ef migrations add`), `POST /email`(202) · `email/resend` · `change-email`(204). 이미 다른 계정이 쓰는 주소면 링크 대신 안내 메일만. 확정하면 대기 칸 비우고 스탬프 변경, 연 브라우저가 본인이면 쿠키 다시 발급, 옛 주소로 변경 안내. `/me`에 `pendingEmail`. 테스트 15건 → **70/70**. 오류 · 메일 문구는 사용자가 다듬음("현재 사용 중인 메일 주소입니다." · "다른 계정에서 이미 사용 중인 메일 주소입니다."), ARCHITECTURE를 거기에 맞춤.
- 개발 서버 관찰(메일 바꾸기, node fetch): 틀린 비밀번호 400 `password` · 지금 주소(대문자) 400 `newEmail` · 비로그인 401 · 요청 202 → `/me` pendingEmail → 새 주소 메일 링크 `/change-email?userId=…&code=…` → PC 쿠키로 확정 204 + 새 쿠키 → 같은 링크 다시 400 → `/me` 새 주소 · pendingEmail null, 폰 쿠키는 1분 안이라 200 → 옛 주소로 "메일 주소 변경 완료 안내". 개발 DB에 마이그레이션 2개 적용 확인. 시험 계정 · Mailpit 메일 지움.
- **테스트가 정말 잡는지**(일부러 코드를 망가뜨려 봄): 재설정 성공 시 잠금 해제 · 확인 처리를 빼면 2건 실패, 링크 경로 오타면 7건 실패, `RefreshSignInAsync`를 빼고 잠금을 끄면 5건 실패. 되돌린 뒤 통과. 메일 바꾸기 테스트는 이 확인을 안 함.

### [설계]
- 비밀번호 · 메일 바꾸기 모두 **지금 비밀번호 + 로그인과 같은 잠금**(5번 · 5분): 쿠키만 훔친 사람이 메일을 바꿔 계정을 가져가지 못하게(0016). `ChangePasswordAsync`는 실패 횟수를 안 세서 먼저 따로 확인한다(소스).
- 새 메일은 바로 바꾸지 않고 확인 대기 칸에 둔다. 확인 전까지 찾기 메일은 옛 주소로. 토큰 목적이 `ChangeEmail:<새 주소>`라 A→B 링크로 C를 확정할 수 없고, 스탬프가 바뀌면(비밀번호 바꾸기 · 다른 기기 로그아웃) 안 쓴 링크가 무효가 된다.
- 사전 검증에서 발견: 확정 링크를 다른 사용자가 로그인해 둔 브라우저에서 열 수 있다 → 쿠키 다시 발급은 로그인한 사람이 그 계정 주인일 때만.
- 다른 기기가 끊기는 건 스탬프 검사 주기 1분 뒤. 테스트는 주기 0인 두 번째 앱으로 본다(`TestAccounts.StampCheckedEveryRequest`).

### 막힌 것
- 일부러 망가뜨린 걸 되돌릴 때 `git checkout`이 아직 추적 안 된 새 파일(`PasswordEndpoints.cs`)은 되돌리지 않음 → 미리 떠 둔 사본으로 되돌리고 55/55 다시 확인. 배운 것: 새 파일을 망가뜨려 볼 때는 사본부터.
- 확인 스크립트를 bash heredoc에 넣었더니 정규식 `\s`의 역슬래시가 빠짐 → 파일로 두고 node로 실행. Mailpit 검색에 한글 제목을 curl 주소로 넣는 것도 깨져서 node fetch로 옮김.

### 이번 세션 커밋
- `6c6590e` refactor(server): 재설정 토큰 공급자(1시간) · 링크 도우미 — 동작은 그대로
- `c94218a` feat(server): 아이디 · 비밀번호 찾기 · 재설정 — POST /api/auth/find-id · forgot-password · reset-password
- `113d391` docs: 재설정 규칙(ARCHITECTURE 5장) — 비밀번호 오류 키는 newPassword
- `79d54f0` test(server): 찾기 · 재설정 테스트 14건
- `d89ee8d` docs: 비밀번호 · 메일 바꾸기 · 다른 기기 로그아웃 설계(0016 · ARCHITECTURE 5장)
- `82df4bb` feat(server): 비밀번호 바꾸기 · 다른 기기 로그아웃 — POST /api/auth/password · logout-others
- `f804e56` docs: 화면 경로에 /change-email(ARCHITECTURE 3장)
- `b26c27a` feat(server): 메일 주소 바꾸기 — POST /api/auth/email · email/resend · change-email

### 다음에 할 일
- **탈퇴** 설계: 비밀번호 확인 · 잠금, 함께 지울 것(지금은 Identity 표뿐, M3부터 구독 등), 쿠키 끊기, 대기 줄에 남은 메일, 탈퇴 안내 메일을 보낼지. 와이어 Account의 탈퇴 대화상자(유예 없이 바로 지움 *(판단)*)와 맞춘다.
- 그다음 요청 횟수 제한(찾기 · 다시 보내기 · 메일 바꾸기 요청이 메일 폭탄이 되지 않게).
- 메일 문구 손볼 곳(사용자 선택): "사용중입니다. 변경할 수 없습니다." 띄어쓰기, "ID/비밀번호" vs "ID · 비밀번호".

---

## 2026-12-04 (2) · 로그인 · 로그아웃 · 나 · 잠금, 찾기 · 재설정 설계 (집 PC)

### 한 일
- **로그인 설계 최종 확인** — 확정 전 사용자 요청으로 한 번 더 따져 봄. `release/11.0` 소스로 다시 확인: `DefaultCsrfProtection` 판정 순서 · `CsrfProtectionMiddleware`가 `IAntiforgeryValidationFeature`에 기록만 함 · `[RequireAntiforgeryToken]`이 미니멀 API에서 켜짐(aspnetcore `CsrfProtectionIntegrationTests`) · `LockoutOptions` 5회 · 5분 · `CookieAuthenticationEvents`의 `DisableCookieRedirect` → 401. 바꾼 것 하나: `AddIdentityCookies`(스킴 4개) 대신 `AddApplicationCookie()`(앱 쿠키 하나 + 스탬프 검사). 대안 `MapIdentityApi` · Bearer · `XSRF-TOKEN` · 로그인 응답 200은 뺌(ARCHITECTURE 5장).
- **① 등록**(사용자 타이핑) — `AddSignInManager` · 앱 쿠키(Strict · Always) · 스탬프 1분 · 잠금 옵션 명시 · `RequireConfirmedEmail=false` · `AddAuthorization`, `/api` 묶음 `RequireAuthorization` · `DisableCookieRedirect` · `RequireAntiforgeryTokenAttribute` + CSRF 판정 필터(403), 가입 · 확인 · 다시 보내기 · health에 `AllowAnonymous`. 관찰: `dotnet test` 19/19 그대로. 개발 서버 curl(`/confirm-email/resend`, 없는 ID): 헤더 없음 · `Sec-Fetch-Site: same-origin` · `Origin: http://localhost:5210` 202, `cross-site` · `same-site` · `Origin: http://evil.test` 403 "허용되지 않은 요청입니다.", cross-site + `{}`는 400(검증 필터가 먼저), `/api/health` 비로그인 200.
- **② `LoginEndpoints`**(사용자 타이핑) — login · logout · me. 검수: 클래스 이름 `LoginEndPoints` → `LoginEndpoints`. `SignOutAsync`는 등록된 스킴만 지움 · 비밀번호 맞힐 때 실패 횟수 초기화가 동시 수정으로 실패하면 `Failed`(소스).
- **③ `LoginTests` 11건**(사용자 타이핑) + `ApiFactory` 기본 주소 `https://localhost` + `TestAccounts.ConfirmedAccount` · `Login`. 검수: 주석 "게정" 오타. 관찰: `dotnet test` 30/30(사용자 6.5초, 고친 뒤 다시 돌려 30/30), 빌드 경고 0.
- **로그아웃 범위**(사용자 결정) — 큰 서비스들의 방식(이 기기만 + 따로 "모든 기기에서 로그아웃", 기기 목록에서 끊기, 국내 금융 앱의 중복 로그인 차단 — 오늘 각 서비스 화면을 연 것은 아님)을 견줘 보고 **이 기기만**, 전체 끊기는 이미 계획에 있던 "다른 기기 로그아웃"으로.
- **찾기 · 재설정 설계 확정** → [decisions/0015](decisions/0015-recovery-unconfirmed-reset-token.md), ARCHITECTURE 5장 줄 고침. ① 코드(토큰 공급자 · 링크 도우미 · 리팩터)를 보여 줬고 타이핑은 다른 기기에서.

### [설계]
- **사전 검증에서 발견**: 0013의 "확인 안 된 메일로는 ID를 안 보냄"이면 확인 전 + ID를 잊은 사람은 막힌다(다시 가입 → "ID 찾기를 이용해 주세요" → ID 찾기가 아무것도 안 보냄, 다시 보내기는 ID로 받음). → 확인 전 계정도 찾기 메일을 받고(ID 찾기 메일엔 확인 링크도), 재설정 성공을 메일 확인으로 친다(0015).
- 재설정 링크 1시간 · 확인 링크 1일: `DataProtectorTokenProvider`가 이름 없는 `IOptions<DataProtectionTokenProviderOptions>`를 받아서, 옵션 형식이 다른 공급자를 하나 더 등록한다. `Name`이 달라 보호 목적도 갈린다.
- `ResetPasswordAsync`: 토큰 검사 → 비밀번호 규칙 → 스탬프 변경. 한 번 쓴 링크 · 그 전 링크 무효, 약한 비밀번호로 실패하면 같은 링크 다시 사용 가능. 잠금은 안 건드림 → 성공 시 직접 풀기.
- 테스트에서 "재설정하면 다른 기기 `/me` 401"은 테스트 호스트만 `SecurityStampValidatorOptions.ValidationInterval = 0`으로 본다. 만료는 테스트 못 함.
- 안 넣은 것: "비밀번호가 바뀌었습니다" 알림 메일(재설정은 메일함 주인이 한 일, 설정의 비밀번호 바꾸기에서 다시 본다) *(판단)*, 요청 횟수 제한(따로 차례).

### 이번 세션 커밋
- `2244797` feat(server): 로그인 · 로그아웃 · 나 · 잠금 — POST /api/auth/login · logout, GET /api/auth/me
- `1f915f4` docs: 로그인 · CSRF · 쿠키 규칙(ARCHITECTURE 4 · 5장) — 로그아웃은 이 기기만
- `4b1185e` docs: 찾기 · 재설정 설계(0015 · ARCHITECTURE 5장) — 확인 전 계정도 찾기 메일, 재설정 링크 1시간

### 다음에 할 일
- **찾기 · 재설정 ①**(동작을 안 바꾸는 조각 — `dotnet test` 30/30 그대로가 기준). 이 세션에서 보여 준 내용:
  - 새 `Accounts/PasswordResetTokenProvider.cs` — `DataProtectorTokenProvider<AppUser>`를 상속(생성자 `IOptions<PasswordResetTokenProviderOptions>`, 공변이라 그대로 넘김) + `PasswordResetTokenProviderOptions : DataProtectionTokenProviderOptions`(`const ProviderName = "PasswordReset"`, 생성자에서 `Name` · `TokenLifespan = 1시간`).
  - 새 `Accounts/AccountLinks.cs` — `Encode(token)`(Base64Url), `ReadAsync(users, userId, code)` → `(AppUser User, string Token)?`(GUID 아님 · 없는 계정 · 깨진 code면 null).
  - `ConfirmEmailEndpoints`는 `is not { } link`로 도우미를 쓰고, `AccountMails`는 `AccountLinks.Encode` — 두 파일의 `System.Text` · `WebUtilities` using 삭제.
  - `Program.cs`: `o.Tokens.PasswordResetTokenProvider = ...ProviderName`, 사슬에 `.AddTokenProvider<PasswordResetTokenProvider>(...ProviderName)`.
  - 검수 때 개발 서버에서 재설정 토큰이 새 공급자로 만들어지는지 따로 확인한다(③ 테스트로는 수명을 못 본다).
- ② `find-id` · `forgot-password` · `reset-password` 엔드포인트 + 메일 두 종류(ID 안내 · 재설정) → ③ 테스트 약 12건(0015 · ARCHITECTURE 5장, 목록은 오늘 대화의 설계: ID 찾기 3 · 재설정 흐름 · 두 번째 사용 · 틀린 링크 · 약한 비밀번호 후 재시도 · 다른 기기 401 · 잠금 해제 · 확인 처리 · 빈 본문 Theory).

---

## 2026-12-04 (1) · 메일 확인 · 다시 보내기, 로그인 설계 (회사 PC)

### 한 일
- **메일 확인**(사용자 타이핑) — `POST /api/auth/confirm-email` `{ userId, code }`. 성공 204, 틀린 이유(ID 형식 · 없는 계정 · 깨진 code · 남의 code · 만료)는 가르지 않고 400 하나("확인 링크가 올바르지 않거나 만료되었습니다."), 빈 본문은 내장 검증 400 `userId` · `code`. 테스트 도우미(`NewName` · `Signup` · `SignupForLink`)를 `TestAccounts`로 옮김. 검수: `SignupTests`에 옛 도우미 사본 두 개가 남아 있었다 — 클래스 안 메서드가 `using static`보다 먼저 잡혀 빌드는 됐지만 사본이 둘인 상태, 지움.
- **확인 메일 다시 보내기**(사용자 타이핑) — `POST /api/auth/confirm-email/resend` `{ userName }`, 언제나 202. 계정이 있고 확인 전일 때만 등록된 주소로 새 링크. 확인 메일 만들기를 `AccountMails.ConfirmAsync`로 꺼내 가입과 같이 쓴다. `FakeMailSender.WaitForAsync`에 `nth` · `Count` 추가, `TestAccounts.ParseLink`.
- 관찰: `dotnet test server/DejaDue.slnx` 15/15(메일 확인 후) → 19/19(다시 보내기 후), 빌드 경고 0. 개발 서버 curl — 확인: 맞는 링크 204 · 같은 링크 다시 204 · 틀린 GUID · `!!!` 400 같은 제목 · `{}` 400 칸 2개, DB `email_confirmed = t`. 다시 보내기: 확인 전 202 → Mailpit "가입 확인" 2통째 · 그 링크 204 / 없는 ID 202 / `{}` 400 `userName` / 확인한 계정 202 · 2초 뒤에도 메일 2통 그대로. 시험 계정 2개 · Mailpit 메일 지움.
- **로그인 설계**(아래 [설계]) — 사용자가 "거의 확정"이라 함. 코드는 아직 안 보여 줌.

### [설계]
- **메일 확인을 POST로**: 메일 검사기 · 미리보기가 링크를 먼저 열어도 확인되지 않게 링크는 화면만 연다 *(판단)*. Identity 소스(`release/11.0`)에서 `ConfirmEmailAsync`는 보안 스탬프를 안 바꾼다 → 같은 링크를 다시 열어도, 다시 보내기 뒤 앞의 링크도 만료 전까지 204. 토큰 유효 시간은 기본 1일(`DataProtectionTokenProviderOptions.TokenLifespan`) — 재설정도 같은 부품이라 재설정 차례에 따로 정한다. `FindByIdAsync`는 GUID가 아니면 예외, `Base64UrlDecode`는 `FormatException` → 둘 다 먼저 걸러 400. 테스트에서 그 두 줄이 빠지면 500이 나서 실패한다(지난번처럼 틀려도 통과하는 테스트가 아님을 따져 봄).
- **감수** *(판단)*: 없는 userId는 해시 없이 빨리 400(UUID v7을 맞혀야 아는 정보), 정확히 같은 순간 두 기기 확인 시 한쪽 `ConcurrencyFailure` 400(다른 쪽이 확인은 끝냄), 만료 테스트 없음(검사기가 `DateTimeOffset.UtcNow`를 직접 읽음).
- **다시 보내기를 ID로**: 로그인 화면 · `/signup/sent`가 아는 것이 ID이고, ID가 있는지는 가입 화면이 이미 알려 준다 *(판단)*. 횟수 제한은 요청 횟수 제한 칸에서 같이(사용자 결정).
- **"안 보냈다"를 기다리지 않고 증명**: 발송기는 줄에서 한 통씩 차례로 보낸다(`MailSendingService`) → 같은 주소로 뒤에 넣은 "가입 안내"가 오면 앞의 것은 이미 다 갔다. 그때 "가입 확인" 수를 센다.
- **로그인 설계 — 사용자 최종 확인 전**(소스는 `dotnet/aspnetcore` `release/11.0`, 2026-12-04):
  - 엔드포인트: `POST /api/auth/login` `{ userName, password, rememberMe }` 204 + 쿠키 / `POST /api/auth/logout` 언제나 204 / `GET /api/auth/me` 200 `{ userName, email }`, 쿠키 없으면 401. 로그인 실패: 빈 칸 400 + `errors` · 틀린 비밀번호와 없는 ID는 같은 400 "ID 또는 비밀번호가 올바르지 않습니다." · 비밀번호는 맞고 확인 전 403 "메일 확인이 필요합니다." · 잠김 429 "로그인 시도가 너무 많습니다. 5분 뒤에 다시 시도해 주세요.". 401은 "로그인 안 됨" 뜻으로만 둔다(인터셉터가 `/login`으로 보냄).
  - **사전 검증에서 발견**: `CheckPasswordSignInCoreAsync`는 `PreSignInCheck`(→ `CanSignInAsync`)를 비밀번호보다 먼저 본다 — `RequireConfirmedEmail`을 켜면 틀린 비밀번호로도 확인 전 계정임이 샌다. 그 옵션은 끄고 `CheckPasswordSignInAsync(user, pw, lockoutOnFailure: true)` 통과 뒤 `EmailConfirmed`를 보고 403 또는 `SignInAsync`.
  - 잠금도 `PreSignInCheck`에서 비밀번호보다 먼저 — 잠긴 동안 맞는 비밀번호도 429, 5번째 실패가 바로 LockedOut(1 ~ 4번째 400). 남이 ID로 5분 잠글 수 있는 것은 감수, 요청 횟수 제한 칸에서 다시 본다 *(판단)*.
  - 쿠키(기본값은 `CookieAuthenticationOptions` 소스): HttpOnly 그대로, SameSite Lax → **Strict** *(판단 — SPA는 연 뒤 같은 출처로 API를 부른다)*, Secure SameAsRequest → **Always**(개발 `http://localhost`는 프론트 단계에서 확인), 14일 · 쓰면 연장 그대로, "이 기기에서 로그인 유지"를 끄면 세션 쿠키. 보안 스탬프 검사 30분 → 1분(0014).
  - **CSRF는 .NET 11 기본 기능**: `WebApplication`이 `CsrfProtectionMiddleware`(`DefaultCsrfProtection` — `Sec-Fetch-Site`가 `same-origin` · `none`이 아니면 거부, 헤더 없으면 `Origin` vs `Host`, 둘 다 없으면 허용)를 자동으로 붙인다. 단 판정만 기록하고 실제 거부는 Minimal API가 **폼을 읽을 때뿐**(`RequestDelegateFactory`) → `/api` 묶음에 `RequireAntiforgeryTokenAttribute` 표시 + 묶음 필터에서 판정이 거짓이면 403. `EndpointMiddleware`는 CSRF 미들웨어가 돌았으면 `UseAntiforgery` 없이도 통과. 토큰 방식(Angular `XSRF-TOKEN`)보다 코드가 적고, `sagming.com` 다른 하위 주소(`same-site`) · 본문 없는 로그아웃도 막는다. M6 리버스 프록시에서 옛 브라우저용 Origin vs Host 비교가 Host · scheme 전달에 기대는 것은 그때 확인.
  - `/api` 묶음에 `RequireAuthorization()` + `DisableCookieRedirect()`(소스 확인), 공개 엔드포인트(가입 · 확인 · 다시 보내기 · 로그인 · 로그아웃 · health)는 엔드포인트마다 `AllowAnonymous()` — 묶음에 걸면 안에서 되돌릴 수 없다.
  - 그 밖 *(판단)*: ID 대소문자는 정규화돼 `ABC`로도 로그인, 지워진 계정 쿠키로 `/me`는 401 + 쿠키 지움, 없는 ID에 더미 해시는 안 함(ID는 공개), 새 비밀값은 DataProtection 키뿐(개발은 기본 위치, 운영은 M6).
  - 코드: `Program.cs`(`AddSignInManager` · 쿠키 · 옵션 · 1분 · `AddAuthorization` · 묶음 설정), 새 `Accounts/LoginEndpoints.cs`, 기존 4개 + health에 `AllowAnonymous()`, 테스트 호스트 기본 주소 `https://localhost`(`CookieContainer`는 Secure 쿠키를 http로 안 보낸다), `TestAccounts`에 "확인까지 끝낸 계정" 도우미. 새 패키지 없음.
  - 테스트 약 10건(합계 약 29): 로그인 204 + 쿠키 속성 → `/me` 200 / 로그인 유지면 만료 붙음 / 쿠키 없이 `/me` 401 / 틀린 비밀번호 · 없는 ID 같은 400 / 확인 전 맞는 비밀번호 403 · 틀린 비밀번호 400 / 4번 400 → 5번째 429 → 맞아도 429 / 로그아웃 → `/me` 401 / `Sec-Fetch-Site: cross-site` · `same-site` 403(Theory) / 빈 본문 400 칸 2개.
- **남은 질문**: 메일을 잘못 쳐서 가입하면 확인 못 한 계정이 그 ID를 계속 쥔다 — 확인 안 된 계정을 지울지(언제 · 어떻게)는 아직 안 정함.

### 이번 세션 커밋
- `782d91f` feat(server): 메일 확인 엔드포인트 — POST /api/auth/confirm-email
- `b740599` docs: 메일 확인 규칙(ARCHITECTURE 5장) — POST로 받기 · 204/400 · 토큰 1일
- `e40a002` feat(server): 확인 메일 다시 보내기 — POST /api/auth/confirm-email/resend
- `02a096e` docs: 확인 메일 다시 보내기 규칙(ARCHITECTURE 5장) — ID로 받기 · 언제나 202

### 다음에 할 일
- 로그인 설계 최종 확인(CSRF를 .NET 11 기본 검사에 기대기 · 쿠키 Strict) → 코드 보여 주기 → 타이핑 · 검수 → `dotnet test` 약 29건. 확정되면 ARCHITECTURE 5장에 옮긴다.

---

## 2026-12-03 (3) · 가입 ④ 테스트 남은 3메서드 (노트북)

### 한 일
- **`SignupTests` 남은 3메서드**(사용자 타이핑, (2)의 설계대로) — 기호 없는 비밀번호로 새 메일 · 있는 메일 둘 다 400, `Assert.Single`로 오류 칸이 `password` 하나인지 보고 두 응답의 `errors["password"]`가 같은지 비교, 두 아이디 모두 행 안 생김 / `[Theory]` 본문 형식 2건(`{}` · `{"userName":"AB","email":"nope","password":"short"}`를 `StringContent`로 글자 그대로) 둘 다 400, 키 `email` · `password` · `userName` / `WithWebHostBuilder(b => b.UseSetting("Accounts:SignupOpen", "false"))` 두 번째 앱에서 GET `open:false`, POST 403 · 제목 "지금은 가입할 수 없습니다.", 행 안 생김.
- 지난 검수에서 본 오타 2곳 고침: `ApiFactory` 주석 `Programs.cs` → `Program.cs`, `NoSymbolPassword` `battary` → `battery`.
- **코드 검수**: Theory 두 번째 줄 키가 `"username"`(소문자 n)이었다. 그대로도 통과했는데, 테스트가 아무것도 못 잡는 상태였다 — 아래 막힌 것. `"userName"`으로 고침.
- 관찰: `dotnet test server/DejaDue.slnx` 합계 10 · 성공 10(사용자 실행 14.4초, 고친 뒤 다시 돌려 8.5초).

### 막힌 것
- **틀린 키인데 통과**: 증상 — `"username"`으로 보낸 줄도 400 · 키 3개로 통과. 원인 — 웹 기본 JSON 설정이 칸 이름 대소문자를 가리지 않아 `username`이 `UserName`에 들어가고, 가렸더라도 빈 칸 `Required` 오류가 같은 `userName` 키로 나온다 — 어느 쪽이든 통과. 해결 — 키 이름을 맞춤. 배운 것 — 오류 "키"만 보는 테스트는 왜 틀렸는지(형식 vs 빈 칸)를 가르지 못한다. 그걸 가려야 할 때는 오류 문구까지 본다 *(판단)*.

### 이번 세션 커밋
- `d408a0f` test(server): 가입 테스트 남은 3메서드 — 약한 비밀번호 · 본문 형식 · 가입 닫힘

### 다음에 할 일
- 메일 확인 · 다시 보내기 엔드포인트 + 테스트.

---

## 2026-12-03 (2) · 가입 ④ 테스트 앞 4건 (회사 PC)

### 한 일
- **가짜 메일 발송기 · 테스트 호스트**(사용자 타이핑) — `FakeMailSender`(`ConcurrentQueue`에 모으고, `WaitForAsync(to, subject)`가 20ms 간격으로 최대 5초 기다린 뒤 `TimeoutException`). `ApiFactory`에 `Accounts:SignupOpen=true` · `App:WebBaseUrl=http://web.test`(`UseSetting`), `ConfigureTestServices`로 `IMailSender`를 가짜로 교체, `Mail` 속성으로 꺼내 본다.
- **`SignupTests` 앞 4건**(사용자 타이핑) — 상태 `open:true` / 새 가입 202 · `Location` 없음 · 본문 빈 것 · `EmailConfirmed=false` · 확인 메일에 `http://web.test/confirm-email?userId=<id>&code=` / 대소문자만 다른 중복 메일 202 · 행 안 생김 · "DejaDue 가입 안내"에 `/find-id` / 중복 아이디 400 `userName` "이미 사용 중인 ID입니다.".
- 관찰: `dotnet test server/DejaDue.slnx` 합계 6 · 성공 6(약 12초, health 2 + 가입 4). `UseSetting`이 `appsettings.json`의 `SignupOpen=false`를 덮어쓴다 — 열린 쪽 테스트가 202로 통과한 것으로 확인.
- 코드 검수는 아직. 눈에 띈 것: `ApiFactory` 주석 `Programs.cs`(→ `Program.cs`), `NoSymbolPassword` 값 `battary`(오타지만 15자 이상 · 기호 없음이라 테스트 뜻은 그대로).

### [설계]
- 가짜 발송기는 대기 줄 → `MailSendingService`를 그대로 거친다. 발송이 요청보다 늦게 일어나서 기다리는 도우미를 둔다. 테스트 클래스끼리 동시에 돌고 팩토리 · 가짜 발송기를 같이 쓰니 아이디 · 메일은 테스트마다 새로 만들고(`"u" + Guid 12자`) 받는 주소로 골라낸다.
- 400 경우에 "메일이 안 갔다"는 보지 않는다 — 안 온 것을 증명하려면 몇 초를 기다려야 한다. 대신 행이 안 생긴 것을 본다 *(판단)*.
- 중복 검사와 `CreateAsync` 사이 경합(`DuplicateEmail` 길)은 재현이 어려워 테스트하지 않는다 *(판단)*.
- 남은 3건: ① 기호 없는 비밀번호로 새 메일 · 있는 메일 둘 다 400, `errors`가 같고(traceId는 요청마다 달라 `errors`만 비교) 키는 `password` 하나, 행 안 생김. ② `{}` · `{"userName":"AB","email":"nope","password":"short"}` 둘 다 400, 키 `email` · `password` · `userName`. ③ `factory.WithWebHostBuilder(b => b.UseSetting("Accounts:SignupOpen", "false"))`로 두 번째 앱 — GET `open:false`, POST 403, 행 안 생김. 다 치면 합계 10.

### 이번 세션 커밋
- `ea72f40` test(server): 가입 테스트 앞 4건 — 가짜 메일 발송기 · 테스트 호스트 설정

### 다음에 할 일
- 가입 ④ 남은 3메서드 → 코드 검수 → `dotnet test` 10건 → 메일 확인 · 다시 보내기.

---

## 2026-12-03 (1) · 가입 ② 메일 대기 줄 · ③ 가입 엔드포인트 (회사 PC)

### 한 일
- **② 메일 대기 줄**(사용자 타이핑) — MailKit 5.0.0(NuGet 2026-11-10, 여전히 최신 · net8.0/net10.0 대상) 추가, `Mail/` 아래 `MailOptions` · `MailQueue`(`OutgoingMail` record + `Channel.CreateUnbounded`) · `IMailSender` · `SmtpMailSender` · `MailSendingService`(`BackgroundService`, 한 통 실패는 로그만, 받는 주소는 안 남김). 등록은 Singleton 둘 + `AddHostedService`, Development `Mail`은 `127.0.0.1:1025`. 검수에서 `TextPart("Plain")` → `"plain"`(MimeKit은 받은 글자 그대로 헤더에 쓴다), 로그 자리 `{Subject}`. 관찰: `dotnet build` 경고 0, `dotnet test` 2/2.
- **③ 가입 엔드포인트**(사용자 타이핑) — `AppOptions`(`App:WebBaseUrl`, 개발 `http://localhost:4200`) · `SignupRequest`(내장 검증) · `SignupEndpoints`(`GET`/`POST /api/auth/signup`, `Results<Accepted, ValidationProblem, ProblemHttpResult>`). 흐름은 ARCHITECTURE 5장 가입 줄.
- **실제 요청으로 확인**(`dotnet run` + curl, 개발 DB · Mailpit): GET 200 `{"open":true}` / 새 가입 202 본문 없음 → Mailpit "DejaDue 가입 확인"(`text/plain; charset=utf-8`, 보낸 사람 `DejaDue <no-reply@dejadue.test>`, 링크 `…/confirm-email?userId=<v7>&code=…`) + `users` 행 `email_confirmed = f` / 같은 메일(대소문자 다름) · 다른 아이디 202 → "DejaDue 가입 안내", 행 안 생김 / 새 메일 · 같은 아이디 400 `userName` / 기호 없는 비밀번호는 새 메일 · 있는 메일 모두 같은 400 `password` / 형식 오류 · 빈 본문 400 camelCase 칸 3개. 응답 시간(데운 뒤 3번씩): 새 가입 0.062 ~ 0.091초, 중복 메일 0.058 ~ 0.077초 — 섞여서 구분이 안 된다. 첫 요청만 3.7초(앱 데우기). 시험 계정 4개 · Mailpit 메일 8통은 지움.
- **문구 말투**(사용자 결정): 화면 · 메일 문구는 해요체가 아니라 합쇼체("~입니다" · "~해 주세요"), 아이디는 "ID". CLAUDE.md 말투 절 고침, DESIGN · 목업의 해요체 예시는 그 화면을 만들 때 맞춘다. 안내 메일은 "가입한 적이 없으면"이 아니라 "가입 시도를 한 적이 없으면"(받는 사람은 이미 가입한 사람이다).
- `.claude/launch.json`(gitignore)에 `api` 항목(`dotnet run --launch-profile http --no-build`, 5210) — 이 기기에만 있다.

### [설계]
- **사전 검증에서 발견**: (5)의 순서대로 "메일 중복이면 바로 202"면, 기호 없는 비밀번호가 있는 메일에선 202 · 새 메일에선 400으로 갈려 가입 여부가 샌다 → 비밀번호 검사기(`users.PasswordValidators`)를 먼저 돌린다. 위 관찰에서 두 경우 같은 400.
- **사전 검증에서 발견**: 중복 검사와 `CreateAsync` 사이에 같은 메일이 먼저 가입하면 `DuplicateEmail` → 중복 메일과 같은 길(안내 메일 + 202). 진짜 같은 순간이면 유일 인덱스 500 — 감수 *(판단)*.
- 가입이 닫혀 있는데 본문도 틀리면 검증 필터가 먼저라 403이 아니라 400 — 새는 정보가 없어 그대로 *(판단)*.
- ④ 테스트는 `IMailSender`를 가짜로 바꿔 보낸 메일을 모으고, 확인 링크의 `code`를 ⑤ 메일 확인 테스트에서 그대로 쓴다 *(판단)*. `Testing` 환경에는 `App` · `Mail` 설정이 없으니 테스트 호스트에서 넣는다.

### 이번 세션 커밋
- `ebabbb2` feat(server): 메일 대기 줄 — Channel + BackgroundService, MailKit 5.0으로 SMTP 발송
- `e955a4b` feat(server): 가입 엔드포인트 — GET/POST /api/auth/signup
- `462d6db` docs: 가입 응답 규칙(ARCHITECTURE 5장) · 화면 문구는 합쇼체(CLAUDE.md)

### 다음에 할 일
- 가입 ④ 테스트(위 [설계]) → 메일 확인 · 다시 보내기.

---

## 2026-12-02 (6) · 노트북 개발 환경 세팅, DataProtection 등록 누락 고침 (노트북)

### 한 일
- 원격 3커밋(집 PC (4) · (5))을 fast-forward로 당김.
- **.NET SDK 11.0.100 설치**(사용자, 공식 설치 파일) — release-metadata로 11.0 최신이 여전히 11.0.100(2026-11-10, 지원 종료 2028-11-14)인 것을 다시 봄. `dotnet --list-sdks` 9.0.313 · 11.0.100, 런타임 11.0.0. 전역 DEVTOOLS "노트북" 절 · 전역 CLAUDE.md(드라이브 사본 포함) 고침.
- 사용자가 순서대로 침: `dotnet tool restore`(dotnet-ef 11.0.0) → `docker compose up -d --wait`(`.env`는 이미 있었음, db · mail Healthy) → `user-secrets set` → `dotnet restore server/DejaDue.slnx` → `dotnet ef database update`. 관찰: `__EFMigrationsHistory`에 `20261202063939_Initial`, `\dt`에 `users` · `user_claims` · `user_logins` · `user_tokens` · 이력 표, `/api/health` → `Healthy`(사용자 브라우저), `dotnet test` 합계 2 · 성공 2.
- **DataProtection 등록**(사용자 타이핑) — `Program.cs`에 `AddDataProtection()`. 아래 막힌 것.
- **테스트 호스트 등록 검사**(사용자 타이핑) — `ApiFactory`에 `UseDefaultServiceProvider`(`ValidateOnBuild` · `ValidateScopes`). 스크래치에서 `AddDataProtection`을 빼면 2건 모두 실패(`IDataProtectionProvider`를 만들 수 없음), 넣으면 2/2. 저장소에서 `dotnet test` 2/2(약 7.6초).
- VS Code 확장 — 추천 7개 중 빠진 2개 설치: Angular Language Service · PostgreSQL(`code --list-extensions`로 봄).

### [설계]
- DataProtection 키는 지금 Windows 사용자 폴더(`%LOCALAPPDATA%`)에 저장된다. 운영 컨테이너는 다시 띄울 때마다 키가 바뀌어 이미 보낸 메일 확인 · 재설정 링크가 무효가 되니 M6 배포 때 키 두는 곳을 정한다 *(판단)* → ARCHITECTURE 10장 미룬 칸 표.
- 로그인 단계에서 `AddAuthentication`을 붙이면 `AddDataProtection`이 한 번 더 불리지만 안에서 TryAdd라 문제없다.

### 막힌 것
- **`dotnet ef`가 `project.assets.json`을 못 찾음**(NETSDK1004) — 원인: 새 클론이라 복원 · 빌드를 한 번도 안 해서 `obj/`가 없었다. `dotnet ef`는 빌드 전에 이 파일로 프로젝트 정보를 읽는다. 해결: `dotnet restore server/DejaDue.slnx`. 배운 것: 새 클론 세팅 순서에 복원을 넣는다(현재 상태 줄).
- **`dotnet ef`가 DbContext를 못 만듦** — 증상: `DataProtectorTokenProvider<AppUser>`를 만들 수 없다(`IDataProtectionProvider` 없음). 원인: ①단계의 `AddDefaultTokenProviders()`는 DataProtection이 필요한데, `AddIdentity`는 `AddAuthentication` → `AddDataProtection`을 부르고 `AddIdentityCore`는 부르지 않는다(aspnetcore 소스 `IdentityServiceCollectionExtensions` · `AuthenticationServiceCollectionExtensions`, 2026-12-02). Development는 `ValidateOnBuild`로 앱이 뜰 때 다 만들어 봐서 터지고, 테스트는 `Testing` 환경이라 검사를 안 해서 통과했다. 집 PC에서는 ①단계 뒤 `dotnet run`을 안 해서 못 봤다. 해결: `AddDataProtection()` + 테스트 호스트에도 검사를 켬. 배운 것: 등록 검사가 꺼진 환경의 테스트는 등록 누락을 못 잡는다 — 이제는 `dotnet test`가 잡는다.

### 이번 세션 커밋
- `ac9a0e8` fix(server): AddDataProtection 등록 — AddIdentityCore는 토큰 공급자의 DataProtection을 넣지 않는다
- `4070685` test(server): 테스트 호스트에 ValidateOnBuild · ValidateScopes를 켠다

### 다음에 할 일
- 가입 ②메일 대기 줄부터(2026-12-02 (5) [설계]대로 코드를 다시 보여 주고 사용자가 침) → ③ → ④.

---

## 2026-12-02 (5) · 계정 API 시작 — 가입 설계, Identity 등록 (집 PC)

### 한 일
- **가입 설계 · 순서** — 가입은 4조각: ① Identity 등록 ② 메일 대기 줄 ③ 가입 엔드포인트 ④ 가입 테스트, 그다음 메일 확인 → 다시 보내기.
- **비밀번호 규칙**(사용자 결정): NIST 800-63B rev4(pages.nist.gov, 2026-12-02 읽음 — 단일 인증은 최소 15자, 조합 규칙 SHALL NOT, 최대 64자 이상 허용)대로 15자 + **ASCII 기호 1자는 꼭**(사용자가 넣고 싶어 함). Identity 기본 `RequireNonAlphanumeric`은 ASCII 영문 · 숫자가 아니면 다 세서(aspnetcore `PasswordValidator.cs` — 공백 · 한글도 통과) 끄고, `SpecialCharPasswordValidator`를 따로 붙임. ARCHITECTURE 5장 가입 줄에 적음.
- **스크래치에서 겪음**(집 PC): .NET 11 내장 검증 `AddValidation()`은 패키지 없이 동작 — `[Required]` · `[RegularExpression]` · `[StringLength]` · `[EmailAddress]`에 한국어 문구, 400 `application/problem+json` 칸별 오류. 다만 칸 이름이 C# 이름(`UserName`) → `CustomizeProblemDetails`에서 camelCase로 바꾸니 내장 검증 · 직접 만든 `Results.ValidationProblem` 둘 다 `userName`(고치려던 aspnetcore PR #62036은 머지 안 되고 닫힘). MailKit 5.0.0 → Mailpit 발송 동작.
- **①단계**(사용자 타이핑): `AddIdentityCore<AppUser>`(아이디 허용 글자 영문 소문자 · 숫자, 메일 유일, 비밀번호 15자 + 기호 검사기, 기본 토큰 공급자), `AddValidation` + camelCase, `AccountOptions`(`Accounts:SignupOpen` — `appsettings.json` false · Development true). 관찰: `dotnet build` 경고 0, `dotnet test` 2/2.
- VS Code PostgreSQL 확장으로 개발 DB 연결(아래 막힌 것).

### [설계]
- **②메일 대기 줄**(코드는 보여 줬고 아직 안 침): `Mail/` 아래 `MailOptions`(Host · Port · FromAddress · FromName) · `MailQueue`(`OutgoingMail(To, Subject, Body)` record + `Channel.CreateUnbounded`) · `IMailSender`(테스트에서 가짜로 바꿀 자리) · `SmtpMailSender`(MailKit, `SecureSocketOptions.None` — 운영 메일 업체 TLS · 인증은 M5) · `MailSendingService`(`BackgroundService`, 한 통 실패는 로그만 — 받는 주소는 로그에 안 남김). 등록은 Singleton 둘 + `AddHostedService`. Development 설정 `Mail`: Host `127.0.0.1` · Port 1025 · FromAddress `no-reply@dejadue.test`.
- **③가입 엔드포인트**: `GET /api/auth/signup` → `{ open }`, `POST /api/auth/signup` → 202 본문 없음, 닫히면 403. 아이디 `^[a-z0-9]{4,20}$`, 메일 모양, 비밀번호 15 ~ 128자. 이미 있는 아이디는 `CreateAsync`의 `DuplicateUserName` → `userName` 칸 "이미 쓰는 아이디예요", `PasswordRequiresSpecialChar` → `password` 칸. 확인 링크는 `App:WebBaseUrl`(개발 `http://localhost:4200`) + `/confirm-email`.
- **사전 검증에서 발견**: 메일 중복 경로는 비밀번호 해시를 안 해서 응답이 빨라 가입 여부가 샌다 → 중복일 때도 더미 해시 한 번 *(판단)*. 0014의 "아이디 4 ~ 20자는 따로 만든 검사기" → 요청 검증 정규식으로(칸별 400이 한 곳에서 나온다), Identity 허용 글자는 뒷받침. 대문자 아이디는 서버가 거절하고 화면이 소문자로 바꿔 준다 *(판단)*. 같은 메일 동시 가입은 DB 유일 인덱스로 500 — 감수 *(판단)*.

### 막힌 것
- **MailKit 5.0에서 `SendAsync(MimeMessage)` 빌드 오류**(스크래치) — 증상: `MimeMessage`에서 `ISendRequest`로 변환할 수 없다. 원인: 5.0이 요청 객체 방식으로 바뀌고 옛 모양은 확장 메서드로 옮김(MailKit `PortingGuide.md` 2.1). 해결: `using MailKit;`. 배운 것: 메이저 버전을 처음 쓸 때는 포팅 안내서를 먼저 본다.
- **VS Code PostgreSQL 확장이 안 붙음** — 증상: SERVER NAME `DejaDue`는 호스트를 못 찾음, `localhost`는 15초 시간 초과. 원인: SERVER NAME은 호스트 칸이고, 이 PC는 `localhost`가 `::1`로 먼저 풀리는데 compose는 `127.0.0.1`에만 연다(TCP로 찔러 봄: 127.0.0.1 붙음 · ::1 실패). 서버(Npgsql)는 다음 주소로 넘어가서 붙었던 것. 해결: SERVER NAME `127.0.0.1`, Port 5442. 배운 것: 로컬 Docker 포트는 `127.0.0.1`로 적는다.

### 이번 세션 커밋
- `9f17b28` docs: 집 PC 개발 환경 세팅
- `80be5f8` feat(server): Identity 등록 — 아이디 · 비밀번호 규칙, 내장 검증 + camelCase 오류, 가입 열고 닫기 설정

### 다음에 할 일
- 회사 PC · 노트북에서: 가입 ②메일 대기 줄부터(위 [설계]대로 코드를 다시 보여 주고 사용자가 침) → ③ → ④.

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
