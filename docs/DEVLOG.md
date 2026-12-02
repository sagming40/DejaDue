# 개발 일지

> 겪은 일 · 막힌 일 · 그때 배운 것을 적는다. **최신이 위.**
> 진행 상황은 [PLAN.md](PLAN.md), 결정의 이유는 [decisions/](decisions/README.md).

## 현재 상태
| 항목 | 내용 |
|---|---|
| 단계 | M1 · 설계 (M0 ✅ 2026-12-01) |
| 진행 중 | M1 닫기 전 점검 끝(2026-12-02 (2)) — 사용자가 결과를 보고 닫을지 정한다 |
| 다음에 할 일 | M1 ✅ · archive → M2(뼈대 + 계정): .NET 11 SDK 설치, 프로젝트 · DB 세우기, Identity 가입 · 로그인 · 비밀번호 찾기 · 탈퇴, Mailpit |
| 기기별로 할 일 | 노트북 · 회사 PC — .NET 11 SDK 설치(사용자가 직접, M2 전에). 회사 PC는 지금 SDK 10.0.404뿐, C: 44.8GB 남음 |

---

## 2026-12-02 (2) · M1 화면 재료 · 값 · PC 홈 · 계정 기능, 닫기 전 점검 (회사 PC)

### 한 일
- **화면 재료 · 움직임** — stack-research `topics/`를 읽고 갑 CDK + aria · 을 Spartan · 병 Angular Material에 G1을 입혀 [mockups/Kit.html](mockups/Kit.html)에서 비교, 움직임 네 개는 브라우저 기본 ↔ Motion 스프링으로 실제로 돌려 봄 → **Spartan + 브라우저 기본**([decisions/0010](decisions/0010-ui-spartan-native-motion.md)). 폰 시트는 끌어 닫기가 있는 Drawer(사용자 질문 "끌어 닫기 필요하지 않아?"에서).
- **DESIGN 4장 남은 값** — [mockups/Tokens.html](mockups/Tokens.html)이 색 대비를 직접 잰다. 밝게의 흐린 글자 4.39 · 민트 3.36 · 민트 위 흰 글자 3.80을 고치고 입력칸 테두리 색을 따로 둠. 간격 4px 8단계, 글자 크기 7단계(최소 12px), 카테고리 팔레트 A 차분한(사용자 선택).
- **와이어 검토** — 건너뜀은 확인 대화상자 대신 되돌리기 알림(사용자), 외화 원화 칸 · 금액 막기 · 판단 6개는 그대로. PC 오른쪽 보조 칸이 "너무 클로드 같다" → 대안 P1 · P2 · P3 · P2 + P3를 [mockups/PcAux.html](mockups/PcAux.html)에 → **PC는 왼쪽 날짜 자 + 합계 옆 넘어온 것 카드 + 카테고리 띠, 폰은 얇은 막대**([decisions/0011](decisions/0011-pc-home-day-ruler.md)). 메뉴 아래 구분선 없앰 · 민트 밑줄을 글자 아래로(사용자 캡처 두 장).
- **계정 기능을 정석대로** — 사용자: "나중을 위해 로그인 제대로". 가입 · 메일 확인 · 비밀번호 찾기 · 탈퇴를 MVP로, 가입은 서버 설정으로 켜고 끔, 2단계 · 패스키 S(F-23), 소셜 로그인(Google · 네이버 · GitHub · Discord) L(F-24) → [decisions/0012](decisions/0012-accounts-signup-reset.md). ARCHITECTURE 3 · 5 · 8장(계정 흐름 표, Mailpit), DATA_MODEL(탈퇴하면 모든 표 cascade), DESIGN 1 · 3장, 와이어 Signup · ForgotPassword · Account · Login 상태.
- **단계 나누기** — M2를 "뼈대 + 계정"과 "구독 · 카테고리 · 결제수단"으로 나누고 뒤 번호를 하나씩 밈(M7까지). 결정 0003 ~ 0011의 M 번호는 고치지 않고 PLAN 2장에 대응을 적음.
- 공식 확인(2026-12-02): npm(Angular 22.3.0 · Spartan brain 1.11.1 · PrimeNG 22.1.6 · Motion 14.14.0 등), Spartan 공식 문서(버전 지원 · Theming), Angular Material 테마 문서, PrimeNG LICENSE.md(22부터 라이선스 키), `@angular/animations` 폐기 표시, Spartan brain Drawer 소스(끌어 닫기), dotnet/aspnetcore `release/11.0` Identity 소스(MapIdentityApi 엔드포인트 · 패스키 형식), Mailpit README(포트 1025 · 8025), Tailwind 4.3.5 `theme.css`(`--spacing`).

### M1 닫기 전 점검
M1은 설계 단계라 코드가 없다. "문서 ↔ 코드"는 **요구사항 ↔ 화면 · 데이터 · 경로**로, "전체 검증"은 **문서 링크 · 목업 로딩**으로 바꿔 했다.

**1. 요구사항 ↔ 설계 대조** (M 기능 F-01 ~ F-14)

| 항목 | 결과 | 근거 |
|---|---|---|
| F-01 계정 | 설계됨 | DESIGN 1 · 3장, ARCHITECTURE 3 · 5장, 와이어 Login · Signup · ForgotPassword · Account, 0012 |
| F-02 · 03 구독 · 주기 | 설계됨 | SubscriptionForm(미리보기 3회), DATA_MODEL `subscriptions` · 5장 말일 · 윤년 |
| F-04 상태 | 설계됨 | SubscriptionDetail `?sheet=status`, DATA_MODEL 3장(날짜 두 개에서 읽음) |
| F-05 가격 변경 | 설계됨 | `?sheet=price`, `subscription_prices` |
| F-06 결제 회차 | 설계됨 | Home 시트 `confirm` · `confirm-fx` · `edit` · `skip`, `occurrences` |
| F-07 · F-12 결제수단 · 카테고리 | 설계됨 | 와이어 두 장, 팔레트 DESIGN 4장 |
| F-08 대시보드 | 설계됨 | 홈 피드 · 카테고리 띠 · PC 날짜 자(0008 · 0011) |
| F-09 환율 | 설계됨 | 홈 "환율 ○일 기준", `fx_rates`, ARCHITECTURE 6장 |
| F-10 알림 | 설계됨 | 설정 · 구독 상세, `notifications` · `push_subscriptions` |
| F-11 폰 · PC · 오프라인 | 설계됨 | `?offline=1`, ARCHITECTURE 7장 |
| F-13 설정 | 설계됨 | Settings 와이어 · `user_settings` |
| F-14 백업 | 설계됨 | Backup 와이어. JSON 모양은 M5로 미룸(DATA_MODEL 6장) |
| REQUIREMENTS 4장 질문 | 14 / 14 답 | DATA_MODEL 5장 |
| PC 설정 화면 | 일부러 미룸 → M2 | 폰과 같은 목록을 가운데 칼럼에(사용자 2026-12-02) |
| G1을 홈 밖 화면에 | 일부러 미룸 → M2 | 실제 화면에 Spartan + DESIGN 값을 입히며 본다(0009 감수할 것) |

요약: 설계됨 12 · 다름 0 · 빠짐 0 · 미룸 2

**2. 전체 검증**

| 검사 | 방법 | 관찰값 |
|---|---|---|
| 문서 · 목업 상대 링크 | node로 `docs/` · CLAUDE.md의 `](…)` · `href` · `src`를 모두 파일로 확인 | 393개 중 깨짐 2 — 둘 다 Styles.html 스크립트 안 `${file}` 템플릿이라 링크가 아님 |
| 목업 로딩 | 정적 서버(5199)에서 35장을 iframe으로 차례로 열기 | 35장 모두 본문 있음 · 보드 안 iframe 97개(Flow 30 · PcLayouts 17 · Styles 43 · PcAux 7) 모두 200 · 스크립트 오류 0 |
| 계정 와이어 상태 | `?state=` · `?sheet=`로 열어 보이는 덩어리 확인 | Signup default · closed · sent, ForgotPassword default · reset이 각각 하나씩만 보임. Account `?sheet=delete`는 대화상자 + 가림막 2개 열림 |
| 테스트 · 빌드 · 운영 | — | 코드 · 운영 전 |

**3. 문서끼리 맞추기** — 단계 번호(M3 ~ M6 → M4 ~ M7)를 ARCHITECTURE · DATA_MODEL · DESIGN · REQUIREMENTS · mockups README에서 맞추고, 구독 쪽 EF Core 설정은 새 M3로. 0005 · 0008 상태 줄에 대체한 결정(0012 · 0011). decisions/README에 0010 ~ 0012. 구독 상세 와이어의 "4장 질문의 답 후보" 메모를 DATA_MODEL 답으로, 카테고리 와이어 "8 ~ 10개"를 "8색 + 없음"으로. PLAN M1 완료 기준을 채움.

**4. 안전 점검**
- 비밀값: `git log -p --all`에서 키 · 비밀번호 · 개인 키 · AWS 키 · IP 모양 검색 0건, 추적 파일에 `.env` · `.db` · 키 파일 0건.
- `.gitignore`에 `.claude/launch.json` · `.claude/settings.local.json`을 더함(기기별 미리보기 경로).
- 의존성 경고: 의존성이 아직 없다(코드 전).
- 남의 데이터 · 비로그인: 규칙은 ARCHITECTURE 4장 · DATA_MODEL 5장, 테스트는 M2 · M3에서 만든다(코드 전이라 "빠짐"으로 치지 않음).

**5. 빠진 것 처리** — 이번에 끝냄: 계정 기능 설계 · 와이어, 판단 메모 두 곳. 미룸: PC 설정 화면 · G1 홈 밖 화면 · 첫 계정 만드는 방법 · Identity 기본값(→ M2, PLAN 3장 "뒤 단계로 미룬 칸").

**확인하지 못한 것** — 실제 폰에서 목업(Chrome 개발 도구 폭으로만 봄), 글꼴 라이선스 · 용량, Drawer 끌기 손맛, `withViewTransitions()`가 `?month=` 이동에도 도는지, 목업 오류 감시는 iframe을 연 뒤에 붙여서 아주 이른 오류는 놓쳤을 수 있다.

### [설계]
- **같은 부품을 폭에 따라 다르게 놓는다**(0011): 폰과 PC 홈이 다른 건 복잡한 게 아니라 정상이다. 날짜 자만 PC 전용 부품.
- **되돌릴 수 있으면 알림, 되돌릴 수 없으면 대화상자**: 건너뜀은 되돌리기 알림, 탈퇴 · 구독 삭제는 대화상자.
- **같은 말을 두 번 하지 않는다**(12-01 B+의 교훈 다시): 넘어온 것은 카드에 이름, 날짜 자에는 "11월" 점만.
- 사전 검증에서 발견(계정 설계): 비밀번호 찾기는 계정 유무와 상관없이 같은 응답이어야 한다 · 메일을 바꾸는 중에는 옛 주소 유지 · 로그인 메일과 알림 메일은 따로 · 탈퇴는 모든 표 cascade · `MapIdentityApi`에 탈퇴 · 로그아웃이 없다.

### 막힌 것
- **셸 문자열 안 백틱이 또 먹힘** — 증상: `node -e "…"` 안에 마크다운 코드(`` ` ``)를 넣었더니 bash가 명령 치환으로 읽어 DESIGN 팔레트 표 · mockups README 한 줄이 빈칸으로 들어감. 원인: 큰따옴표 안 백틱. 해결: 편집 도구로 다시 고치고, 그 뒤로는 스크립트를 파일로 써서 실행. 배운 것: 12-01 (8) · 12-02 (1)과 같은 함정 — 마크다운 내용은 셸 문자열로 넘기지 않는다.
- **Browser pane이 숨겨져 rAF가 멈춤** — 움직임 데모 타이밍 확인이 엇나감(Motion 애니메이션이 끝나지 않음). 기능만 확인하고 손맛은 사용자에게 맡김.

### 이번 세션 커밋
- `7b76999` Kit 보드 / `046b179` 0010 Spartan + 브라우저 기본
- `73ad9af` Tokens 보드 / `3b06145` DESIGN 4장 값
- `60350bc` 되돌리기 알림 · 보조 칸 대안 / `7e2df09` PcAux 보드 / `4458f87` · `bd3831d` · `faa232d` · `f46f340` · `e6911ac` PC 홈 다듬기 / `9021a8a` 0011 / `654f054` 카테고리 메모
- `1b12821` 메뉴 구분선 / `c49cc84` 민트 밑줄
- (이 블록과 같이) 계정 기능 0012 · 단계 나누기 · M1 점검

### 다음에 할 일
- 사용자가 점검 결과를 보고 M1을 닫으면: PLAN M1 ✅, 12-01 (8) · 12-02 (1) · (2) 블록을 `archive/DEVLOG_M1.md`로.
- M2: .NET 11 SDK 설치(사용자) → `dotnet new` · `ng new`(타이핑 학습 모드) → Identity 계정 흐름 → Mailpit.

---

## 2026-12-02 (1) · M1 홈 배치 · DATA_MODEL · ARCHITECTURE · 디자인 방향 (회사 PC)

### 한 일
- **홈 배치 확정** — 사용자가 "시안은 다 마음에 드니 확장성이 가장 좋은 것으로"라고 기준을 바꿨다 → 홈은 E 세로 피드, 큰 이동은 폰 탭 3개 · PC 위쪽 메뉴([decisions/0008](decisions/0008-home-feed-top-menu.md)). "결제" 화면을 없애고 홈 피드에 합쳤다. DESIGN 1 ~ 3장을 다시 썼다.
- **와이어 다시 그림** — 홈(폰 · PC)에 확인 시트 · 대화상자 3종과 빈 상태 2종(`?state=empty` · `quiet`)을 붙이고, PC 구독을 위쪽 메뉴 + 가운데 칼럼(상세는 `?view=detail`)으로. `Payments` 화면 삭제, Flow 보드를 새 흐름으로.
- **[DATA_MODEL.md](DATA_MODEL.md)** — 표 10개, REQUIREMENTS 4장 질문 14개의 답. 사용자 확정("개발하다 바꾸고 싶거나 궁금한 것은 그때 바로 묻는다").
- **[ARCHITECTURE.md](ARCHITECTURE.md)** — 프로세스 하나, 화면 경로, API 계약, 인증 흐름, 예약 작업 주기, 개발 포트(Postgres 5442 · API 5210 · Angular 4200). 사용자 확정.
- **디자인 방향 확정** — 시안 8개를 홈에 입혀 [mockups/Styles.html](mockups/Styles.html)에서 비교. A 영수증 · B 일력 · C 궤도 → (더 보자) D 딱지 · E 게시판 · F 가계부 → (색은 민트나 보라) 여섯 모양을 두 색으로 → (민트, 보라는 흔하다) G 궤도 + 큰 날짜 → **G1 명조**([decisions/0009](decisions/0009-design-night-almanac.md), DESIGN 4장).
- CLAUDE.md 문서 지도에 DATA_MODEL · ARCHITECTURE, "기기" 표에 회사 PC(2026-12-02 클론), 함정의 Postgres 포트 · .NET SDK 줄.
- 검증(관찰값): 마지막 검사에서 문서 · 목업 상대 링크 298개 중 깨짐 0. 로컬 정적 서버에서 Flow 보드 iframe 24개 · 배치 비교 보드 17개 · 시안 보드 43개 주소가 모두 200. 홈 와이어(PC · 폰)를 기본 · empty · quiet · 시트 3종 · offline으로 띄워 피드 7줄 / 0줄 · 대화상자 1개 · 메뉴 "홈/구독/설정"을 스크립트로 확인. 시안은 폰 375×812 · PC 1280×800에서 직접 봄(잘린 이름 0개 · 가로 넘침 없음).
- 확인 못 한 것: 색 대비 수치, 글꼴(Noto Serif KR · Pretendard) 라이선스 · 용량, 실제 폰 화면. 디자인은 홈 한 화면만 입혀 보고 정했다. cbt-journal의 DB 포트(이 기기에 저장소 없음).

### [설계]
- **고를 것이 섞여 있으면 층을 나눈다**: 배치 8안은 "한 달을 어떤 모양으로"와 "화면을 어떻게 오가나"가 섞여 있었고, 디자인 시안은 "색"과 "모양"이 섞여 있었다. 둘 다 한 층을 먼저 고정하니 나머지가 쉽게 골라졌다.
- **지난 일은 저장하고 앞날은 계산한다**: 회차는 결제일에 생기는 사실 기록이고, 다음 결제일 · 피드의 앞날 · 폼 미리보기 · 며칠 전 알림은 첫 결제일 · 주기 · 가격 이력에서 같은 계산 하나로 나온다. 상태(체험 · 해지 예정 · 해지됨)도 저장하지 않고 날짜 두 개에서 읽는다.
- **돈 계산은 서버만 한다**: 합계 · 환산 · 다음 결제일을 C#과 TypeScript 양쪽에 두면 어긋난다.
- **색은 상태다**(0009): 민트 = 다가오는 것, 호박색 = 놓친 것, 회색 = 지난 것. 민트 하나로 맞추면 다가오는 결제와 놓친 결제가 갈리지 않아 호박색을 남겼다.
- 사전 검증에서 발견(문서 설계 단계, 돌려 본 것 아님):
  - E 와이어에 카테고리 비율(F-08) 자리가 없었다 → PC 보조 칸 · 폰 접힌 줄.
  - 지난달 확인 필요가 달을 넘겨야만 보이면 잊힌다 → 어느 달을 보든 모아 보여 준다.
  - 며칠 전 알림은 회차가 생기기 전에 나간다 → 알림 표는 회차 ID가 아니라 (구독, 예정일)을 가리키고(0004의 "(회차, 채널, 종류)"와 다르다), 그 알림을 누르면 확인 시트가 아니라 구독 상세로 간다.
  - 첫 결제일이 과거인 구독을 등록하면 지난 회차가 한꺼번에 생긴다 → 구독마다 "어디까지 만들었나" 날짜.
  - 메일 알림은 기기 칸이 비어 유일 제약이 듣지 않는다 → `NULLS NOT DISTINCT`.
  - 자정 직후 폰을 열면 작업이 아직 안 돌아 오늘 회차가 없다 → 홈 피드를 열 때도 회차 만들기를 부른다.
- 공식 문서로 확인(2026-12-02): PostgreSQL 18 `uuidv7()` · `UNIQUE NULLS NOT DISTINCT`, NodaTime `PlusMonths` · `PlusYears`의 말일 줄이기(그래서 직전 결제일이 아니라 첫 결제일에서 더한다), Npgsql `xmin` 행 버전 `IsRowVersion()`.

### 막힌 것
- **Bash 히어독 안에 `node -e "…"`를 길게 넣다가 따옴표가 엇갈림** — 증상: `unexpected EOF while looking for matching` 으로 명령 전체가 실행되지 않음(파일은 그대로였다). 원인: CSS 히어독 뒤에 작은따옴표 · 백슬래시가 섞인 node 한 줄을 이어 붙였다. 해결: 긴 내용은 파일 쓰기 도구로 임시 파일에 쓰고 `cat >>`로 붙이고, 고치기는 편집 도구로 했다. 배운 것: 12-01 (8)과 같은 함정이다 — 여러 줄 내용을 셸 문자열로 넘기지 않는다.
- **읽기와 커밋을 한 명령에 묶었더니 권한에서 거절됨** — 증상: 드라이브의 stack-research 문서를 읽는 것과 `git commit · push`를 한 줄에 넣은 명령이 거절. 해결: 나눠서 실행. stack-research `topics/`는 이번에 읽지 못했고 화면 재료를 고를 때 읽는다.
- **목업 규칙과 다르게 한 것** — 전역 목업 형식은 "버린 시안도 지우지 않고 비교용으로 남긴다"인데, 옛 사이드바 홈 · 구독 · 결제 와이어는 같은 파일 이름에 새 그림을 덮어써서 남지 않았다. 배치 비교 보드의 "지금 안" 자리에는 git 커밋 `9de6696`을 가리키는 문구만 있다.

### 이번 세션 커밋
- `327bbf0` 홈 배치 0008 · DESIGN 1 ~ 3장 / `f6306c3` 와이어를 0008 뼈대로
- `021d834` DATA_MODEL 초안 / `c669125` 확정 · "나중에" 버튼 뺌
- `3ff4633` ARCHITECTURE 초안 / `11165dd` 확정 · 시안 A · B · C
- `1f9bc5d` 시안 D · E · F / `24347d5` 포인트 색 바꾸기 / `da64b67` 민트로 / `7bfcd5b` 시안 G
- `9f9b831` 디자인 방향 G1 확정 · decisions/0009

### 다음에 할 일
- 화면 재료 · 움직임 도구: stack-research `topics/ui_components.md` · `animation_ui.md`를 먼저 읽고(0003은 `@angular/cdk` · `@angular/aria` + Tailwind에서 시작), 후보를 G1을 입힌 모습으로 나란히 놓고 고른다.
- DESIGN 4장 나머지: 간격 단위 · 글자 크기 단계 · 카테고리 팔레트(어두운 바탕에서 읽히는 8 ~ 10색), 색 대비 재기.
- G1을 구독 목록 · 폼 · 시트에도 입혀 볼지 사용자에게 묻는다(지금은 홈 한 화면).
- PLAN M1 완료 기준을 채우고 `/milestone-close`.
- 전역 `DEVTOOLS.md` "회사 PC" 절의 C: 용량이 "약 9GB"로 남아 있다(지금 44.8GB) — 전역 파일이라 이 세션에서 고치지 않았다.

---

## 2026-12-01 (8) · M1 화면 목록 · 와이어 · PC 배치 8안 (노트북)

### 한 일
- **화면 목록 · 이동**: REQUIREMENTS M 기능을 화면에 붙여 13개 화면(시트 포함)과 폰 아래쪽 탭 4개(홈 · 결제 · 구독 · 설정)를 정했다 → 새 문서 [DESIGN.md](DESIGN.md) 1 ~ 3장.
- **거친 와이어**: 회색 상자 HTML로 폰 10 · PC 3화면, 흐름 보드 [Flow.html](mockups/Flow.html). 주소 파라미터 `?offline=1` · `?state=empty` · `?sheet=` · `?memo=0` · `?edit=1`. 노란 메모로 "왜 이렇게 놓았나"를 화면 옆에 적었다.
- **REQUIREMENTS 빈 곳**(와이어를 그리다 찾음): F-01 비밀번호 바꾸기, F-06 확인 고치기 · 취소, F-07 · F-12 지우면 "없음"으로, F-10 구독별 알림 끄기, F-13 알림 채널(기기별 푸시 · 메일 주소), F-22 달력(S). 4장 질문 2개 — 외화 원화 금액을 아직 모를 때, 기준 통화를 바꿀 때.
- 로그인 문구를 사용자 요청으로 "잊고 있던 내 구독, 스마트하게 관리하자"로.
- **PC 배치 다시 고르기**: 사용자가 사이드바 + 목록 · 상세 두 칸이 "SubLog를 따라가고 딱딱하다"고 함 → A 위쪽 메뉴 · B 한 달 타임라인 · C 카드 → (B가 좋은데 A의 숫자가 잘 읽힌다) B+ → (B+가 조잡하다) B2 → (그냥 B? 더 보자) D 달력 칸 · E 세로 피드 · F 원형 시계. 모두 PC + 폰 홈, 비교 보드 [PcLayouts.html](mockups/PcLayouts.html)에 표 두 개 *(판단)*. 결정은 회사 PC에서 하기로.
- mockups를 `mobile/` · `desktop/` 폴더로 나눴다(사용자 요청). 파일 이름의 `.mobile` · `.desktop`은 편집기 탭 구분용으로 남겼다. D · E · F · B2 숫자를 맞추려고 예시 데이터를 [month.js](mockups/month.js) 한 곳에 모았다.
- 검증(관찰값): 문서 · 와이어 상대 링크 깨짐 0건. 로컬 정적 서버에서 Flow 보드 iframe 24개, PcLayouts 보드 19개가 모두 그려지는 것을 스크립트로 확인. PC 1280×800 · 폰 약 400px 폭에서 화면을 직접 봄.

### [설계]
- **같은 정보를 세 번 말하면 조잡해진다**(B+에서 배움): 숫자 · 누적 띠 · 막대 색으로 냈음 · 확인 필요 · 남음을 겹쳐 보이니 큰 숫자 넷이 다퉜다. 크기 차이로 "대장"을 하나 두고 나머지는 한 줄 문장으로(B2).
- "확인 필요"(결제일은 지났는데 확인 안 한 돈)를 냈음 · 남음과 따로 센다 — F-06 회차가 이 앱의 핵심이라 숫자에서도 갈라 둔다 *(판단)*.
- 구독 수정 폼에서는 금액을 막고 "가격 변경"으로 보낸다(F-05, 지난 회차 예정 금액 보호) *(판단)*.
- B · D · E · F 비교에서 내 판단: B는 "얼마"(막대 높이), D는 "언제"(요일), E는 "확인하기"(그 자리에서)가 강하다. E면 홈과 결제 탭이 거의 같아져 폰 탭을 3개로 줄일 수 있다.

### 막힌 것
- **Claude 앱 미리보기 창에서 shared.css가 안 붙음** — 증상: 와이어가 맨 글자로만 보임. 원인: 미리보기가 로컬 파일을 한 장씩 떼어(data: 주소) 열어 상대 경로 CSS · JS를 못 읽는다. 해결: node 내장 `http` 20줄 정적 서버를 띄워 봄(서버 스크립트는 이 기기 임시 폴더, 실행 설정 `.claude/launch.json`은 경로가 기기별이라 커밋 안 함). 배운 것: 일반 Chrome · Edge에서 파일을 바로 열면 서버 없이 보인다 — mockups README에 적음.
- Bash 히어독으로 PC 와이어 세 장을 한 번에 쓰다가 `unexpected EOF while looking for matching` 파싱 오류 — 파일 쓰기 도구로 한 장씩 다시 썼다.

### 이번 세션 커밋
- `7cbc51f` 화면 목록 · 이동 · 거친 와이어, REQUIREMENTS 빈 곳
- `0aac5a4` PC 배치 A · B · C, mockups 폴더 나누기
- `5d58a19` B+ · `52b498d` B2 · `b182bc5` D · E · F

### 다음에 할 일
- 회사 PC에서 PcLayouts.html로 배치 고르기 → 고른 안으로 DESIGN 2장 이동 표 · decisions/0008(검토한 대안 = 나머지 안) · 폰 탭 수 · F-22 정리. 지금 DESIGN 2장 표는 옛 사이드바 안 그대로다.

---

## 2026-12-01 (7) · M0 닫기 · 저장소 설명 (노트북)

### 한 일
- 사용자가 M0 닫기 점검 결과(archive [DEVLOG_M0.md](archive/DEVLOG_M0.md) (6))를 보고 닫으라고 했다 → PLAN M0 ✅ 2026-12-01, 날짜 블록 (1) ~ (6)을 `archive/DEVLOG_M0.md`로 옮기고 상대 링크를 `../`로 맞췄다(문서 상대 링크 검사 깨짐 0건).
- GitHub 저장소 설명을 "구독 서비스 관리 데스크톱 앱" → "폰 · PC에서 쓰는 구독 결제 관리 웹앱(PWA) — ASP.NET Core + Angular"로 고쳤다(사용자 확인 뒤 `gh repo edit`, `gh repo view`로 다시 읽어 바뀐 값 확인).
- 이 세션에서 stack-research 저장소에도 이번에 확인한 것(ASP.NET Core · Angular 부품 줄, .NET 10 · 11 지원 종료일이 같다는 것, `@angular/aria`)을 돌려 넣었다 — 그 저장소 `1014a53`.

### 이번 세션 커밋
- `a3c6341` M0 ✅ · archive

### 다음에 할 일
- "현재 상태" 그대로 — M1 화면 흐름 · 와이어부터.

---

## M0 · 요구사항 · 스택 고르기 (2026-12-01) — [archive/DEVLOG_M0.md](archive/DEVLOG_M0.md)

옛 SubLog를 서버 + DB + PWA로 다시 설계하기로 하고(0001), 스택을 ASP.NET Core(.NET 11) · Angular 22 · PostgreSQL 18 · GitHub Actions로 정했다(0002 ~ 0007). 외부 데이터 조건을 공식 페이지로 확인했고, 닫기 점검에서 S 기능 단계(M6)를 더했다.
