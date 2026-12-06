# 목업

> **화면 그림을 모아 두는 곳이다** — 지금은 M1의 거친 와이어(회색 상자)만 있다.
> 화면 목록 · 이동 · 화면별 규칙의 원본은 [DESIGN.md](../DESIGN.md), 목업은 그 결정을 보여 주는 참고 자료다. 형식은 전역 `docs-setup` 스킬 `assets/mockups.md`.

## 폴더

| 어디 | 무엇 |
|---|---|
| 바로 아래 | 보드(`Flow.html` · `PcLayouts.html`)와 공용 `shared.css` · `shared.js`(와이어) · `styled.css` · `styled.js`(디자인 시안) · `month.js`(한 달 배치 비교용 예시 데이터) |
| `mobile/` | 폰 화면(390px) |
| `desktop/` | PC 화면(1280px) |

파일 이름은 폴더와 겹쳐도 `화면.기기.html`을 그대로 둔다 — 편집기 탭에 `Home.html`이 둘 떠서 헷갈리지 않게.

## 보는 방법

- 파일을 브라우저(Chrome · Edge)로 바로 연다. 전체는 [Flow.html](Flow.html) 한 장에서 본다.
- Claude 데스크톱 앱 미리보기 창은 파일을 한 장씩 떼어 열어 `shared.css`가 붙지 않는다(겪음, 2026-12-01). 거기서 볼 때는 아무 정적 서버로 이 폴더를 띄운다 — node 내장 `http`로 짠 20줄 서버로 확인했다.
- 주소 파라미터(공용 [shared.js](shared.js)):

| 파라미터 | 하는 일 |
|---|---|
| `?offline=1` | 오프라인 띠 + 쓰기 버튼 흐리게(F-11) |
| `?state=empty` | 데이터 0건일 때 |
| `?state=quiet` | 홈 — 구독은 있는데 그 달 결제가 0건일 때 |
| `?state=이름` (계정 화면) | 한 파일 안의 다른 상태를 본다 — `data-st="이름"`인 덩어리만 보인다(아래 표의 화면별 이름) |
| `?view=detail` | PC 구독 — 목록 대신 상세 페이지 |
| `?sheet=이름` | 시트 · 대화상자 · 알림 열기 — 화면마다 이름이 다르다(아래 표) |
| `?memo=0` | 노란 설명 메모 숨기기 |
| `?edit=1` | 구독 폼을 수정 모드로 |
| `?style=receipt` · `almanac` · `orbit` · `sticker` · `poster` · `notebook` | 디자인 시안 고르기(`HomeStyled`만, [styled.js](styled.js)) |
| `?dark=1` | 어두운 테마(`HomeStyled`만) |
| `?accent=mint` · `violet` | 포인트 색만 바꾸기(`HomeStyled`만) |
| `?day=serif` · `bold` | 궤도 시안에 큰 날짜 칸 세우기 — G안(`?style=orbit`과 같이) |
| `?v=A` ~ `I` · `&screen=login` · `signup` · `&light=1` | 로그인 · 가입 시안 고르기 · 화면 · 밝게(`AuthStyled`만, [auth.js](auth.js)). 상태는 `?state=failed` · `unconfirmed` · `sending` · `empty`(로그인) · `mismatch` · `sent`(가입) |

## 파일

예시 데이터는 모두 지어낸 것이다(구독 이름 · 금액 · 환율).

| 파일 | 화면 | 시트 | DESIGN |
|---|---|---|---|
| [Flow.html](Flow.html) | 보드 — 흐름 · 상태 · PC를 한눈에 | | 1 · 2장 |
| [Home.mobile.html](mobile/Home.mobile.html) · [desktop](desktop/Home.desktop.html) | **홈 — 한 달 세로 피드**(확인 시트 · 대화상자 포함) | `confirm` · `confirm-fx` · `edit` · `skip`(되돌리기 알림) | 1 ~ 3장 |
| [Styles.html](Styles.html) | 보드 — 디자인 시안 비교: A 영수증 · B 일력 · C 궤도 · D 딱지 · E 게시판 · F 가계부, 폰 · PC, 밝게 · 어둡게 | | 4장 |
| [Kit.html](Kit.html) | 보드 — 화면 재료(갑 CDK + aria · 을 Spartan · 병 Angular Material)를 G1에 입혀 같은 확인 시트 · 부품 낱개로 비교 + 움직임 데모(브라우저 기본 ↔ Motion 스프링, 실제로 돈다). 정적 서버로 연다(`month.js`를 읽는다) | | 4장 |
| [PcAux.html](PcAux.html) | 보드 — PC 홈 보조 칸 네 안을 나란히(아래 `HomeAux`를 줄여 넣음) | | 2 · 4장 |
| [HomeAux.desktop.html](desktop/HomeAux.desktop.html) | PC 홈 보조 칸 대안(G1): `?aux=side`(지금 오른쪽 칸) · `none`(P1 한 칼럼) · `band`(P2 머리 띠) · `ruler`(P3 왼쪽 날짜 자) · `ruler2`(P3 + 카테고리 띠) · `both`(P2 + P3) · `phone`(폰 제안: 얇은 막대, `&open=1` 펼침). `?memo=0`으로 메모 숨김 | | 2 · 4장 |
| [Tokens.html](Tokens.html) | 보드 — DESIGN 4장 남은 값: 색 대비(페이지가 값으로 직접 잼) · 간격 4px 단계 · 글자 크기 7단계 · 카테고리 팔레트 A 차분한 · B 선명한(색약 흉내 포함), 어둡게 · 밝게 | | 4장 |
| [HomeStyled.mobile.html](mobile/HomeStyled.mobile.html) · [desktop](desktop/HomeStyled.desktop.html) | 홈에 디자인 시안을 입힌 것(공용 [styled.css](styled.css) · [styled.js](styled.js)). 글꼴은 CDN에서 받는다 | | 4장 |
| [PcLayouts.html](PcLayouts.html) | 보드 — 배치 비교 8안: 지금 안(사이드바) · A · B · C · B+ · B2 · D · E · F | | 2장 |
| [LayoutA](desktop/LayoutA.desktop.html) · [LayoutB](desktop/LayoutB.desktop.html) · [LayoutC](desktop/LayoutC.desktop.html) | PC 배치 A 위쪽 메뉴 · B 타임라인 · C 카드 | `?view=subs` | 2장 |
| [HomeB.mobile.html](mobile/HomeB.mobile.html) | 폰 홈 — B안을 옮긴 것 | | 2장 |
| [LayoutBplus](desktop/LayoutBplus.desktop.html) · [HomeBplus.mobile.html](mobile/HomeBplus.mobile.html) | B+ — A의 숫자 세 개 + B의 타임라인 (PC · 폰 홈) | | 2장 |
| [LayoutB2](desktop/LayoutB2.desktop.html) · [HomeB2.mobile.html](mobile/HomeB2.mobile.html) | B2 — B + 문장 한 줄 (PC · 폰 홈) | | 2장 |
| [LayoutD](desktop/LayoutD.desktop.html) · [LayoutF](desktop/LayoutF.desktop.html) · 폰 [D](mobile/HomeD.mobile.html) · [F](mobile/HomeF.mobile.html) | D 달력 칸 · F 원형 시계 (같은 데이터 [month.js](month.js)). E는 채택해 홈이 됐다 | | 2장 |
| [Login.mobile.html](mobile/Login.mobile.html) | 로그인(아이디 + 비밀번호, 0013) — 아이디 찾기 · 비밀번호 찾기 · 가입 링크. `?state=failed` · `unconfirmed` | | 1 · 3장 |
| [AuthStyles.html](AuthStyles.html) | 보드 — 로그인 · 가입 디자인 시안 비교(2026-12-06): H 정석 · A 지금 구현 · B 밤하늘 날짜 · C 두 칸(다가오는 결제) · D 카드 없이 · E 유리 카드 · F 미니멀 · 왼쪽 정렬 · G 아래 시트 · I 섞기(C 두 칸 + D 카드 없이 + H 비밀번호 찾기 자리, 2026-12-06 사용자 제안), 폰 로그인 · 폰 가입 · PC 로그인, 위 단추로 밝게 · 상태. 정적 서버로 연다(틀 안에 화면을 넣는다). 고르기 전 조사는 [research/login-screens.md](../research/login-screens.md) | | 3 · 4장 |
| [AuthStyled.mobile.html](mobile/AuthStyled.mobile.html) · [desktop](desktop/AuthStyled.desktop.html) | 로그인 · 가입에 G1을 입힌 것(공용 [auth.css](auth.css) · [auth.js](auth.js)). 글꼴은 CDN에서 받는다 | | 3 · 4장 |
| [Signup.mobile.html](mobile/Signup.mobile.html) | 회원가입. `?state=closed`(가입 닫힘) · `sent` · `confirmed` · `badlink` | | 1 · 3장 |
| [ForgotPassword.mobile.html](mobile/ForgotPassword.mobile.html) | 아이디 찾기 · 비밀번호 찾기 · 재설정. `?state=findid` · `findid-sent` · `sent` · `reset` · `expired` | | 1 · 3장 |
| [Account.mobile.html](mobile/Account.mobile.html) | 계정 — 메일 · 비밀번호 바꾸기 · 다른 기기 로그아웃 · 로그아웃 · 탈퇴. `?state=pending` | `email` · `password` · `delete` | 1 · 3장 |
| [Subscriptions.mobile.html](mobile/Subscriptions.mobile.html) · [desktop](desktop/Subscriptions.desktop.html) | 구독 목록(PC는 `?view=detail`로 상세 페이지) | | 1장 |
| [SubscriptionDetail.mobile.html](mobile/SubscriptionDetail.mobile.html) | 구독 상세 | `price` · `status` | 1장 |
| [SubscriptionForm.mobile.html](mobile/SubscriptionForm.mobile.html) | 구독 추가 · 수정 | | 1장 |
| [Settings.mobile.html](mobile/Settings.mobile.html) | 설정(계정 줄은 Account로) | | 1장 |
| [Categories.mobile.html](mobile/Categories.mobile.html) | 카테고리 | `add` · `delete` | 1장 |
| [PaymentMethods.mobile.html](mobile/PaymentMethods.mobile.html) | 결제수단 | | 1장 |
| [Backup.mobile.html](mobile/Backup.mobile.html) | 백업 · 가져오기 | | 1장 |

## 채택

| 무엇 | 상태 |
|---|---|
| PC 홈 보조 칸 | **오른쪽 보조 칸 → 왼쪽 날짜 자 + 합계 옆 넘어온 것 + 카테고리 띠, 폰은 얇은 카테고리 막대** (2026-12-02, [decisions/0011](../decisions/0011-pc-home-day-ruler.md)). `HomeAux` `?aux=ruler2` · `phone`, 비교는 `PcAux.html`. 나머지 안(side · none · band · both · ruler)은 비교용으로 남긴다 |
| 홈 배치 | **E 세로 피드 + 위쪽 메뉴 · 탭 3개 채택** (2026-12-02, [decisions/0008](../decisions/0008-home-feed-top-menu.md)). 거친 경로 — 사이드바가 SubLog 같고 딱딱하다 → B가 좋고 A의 숫자가 잘 읽힌다 → B+ → 조잡하다(같은 정보 세 번) → B2 → D · E · F도 보자 → 확장성 기준으로 E |
| 거친 와이어 — 전체 화면 | 사용자 검토 중. 2026-12-02에 홈 · PC 구독 · 흐름 보드를 0008 뼈대로 다시 그렸다(결제 화면은 홈에 합침) |
| 옛 안 — 탭 4개 · 결제 화면 · PC 사이드바 + 두 칸 | 없앴다. 그림은 git 커밋 `9de6696`에서 본다 |
| 배치 비교 안 A · B · C · B+ · B2 · D · F | 채택 안 함 — 비교 기록으로 남긴다. 폰 아래쪽 탭만 공용 스크립트를 따라 3개로 보인다 |
| 디자인 시안 | **G1 채택** — 궤도 + 큰 날짜, 명조, 민트 (2026-12-02, [decisions/0009](../decisions/0009-design-night-almanac.md)). `HomeStyled` `?style=orbit&day=serif`(어둡게는 `&dark=1`). A 영수증 · B 일력 · C 궤도 · D 딱지 · E 게시판 · F 가계부 · G2 굵은 고딕 · 보라 포인트 색은 채택 안 함 — 비교용으로 남긴다. 홈 한 화면만 입혔다 |
| 화면 재료 · 움직임 | **을 Spartan + 브라우저 기본 채택** (2026-12-02, [decisions/0010](../decisions/0010-ui-spartan-native-motion.md)). `Kit.html`의 갑 CDK + aria · 병 Angular Material · Motion 스프링은 비교용으로 남긴다. 폰 시트는 Drawer(끌어 닫기) |
| 간격 · 글자 크기 · 카테고리 팔레트 · 색 대비 | **팔레트 A 차분한 채택**, 나머지 값은 `Tokens.html` 제안 그대로 (2026-12-02, DESIGN 4장이 원본). B 선명한은 비교용으로 남긴다. `HomeStyled`는 고치기 전 값(밝게의 흐린 글자 · 민트, 11px)으로 남아 있다 |
