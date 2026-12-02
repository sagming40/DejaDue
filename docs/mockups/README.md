# 목업

> **화면 그림을 모아 두는 곳이다** — 지금은 M1 첫 조각인 거친 와이어(회색 상자)만 있다.
> 화면 목록 · 이동 · 화면별 규칙의 원본은 [DESIGN.md](../DESIGN.md), 목업은 그 결정을 보여 주는 참고 자료다. 형식은 전역 `docs-setup` 스킬 `assets/mockups.md`.

## 폴더

| 어디 | 무엇 |
|---|---|
| 바로 아래 | 보드(`Flow.html` · `PcLayouts.html`)와 공용 `shared.css` · `shared.js` · `month.js`(한 달 배치 비교용 예시 데이터) |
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
| `?sheet=이름` | 시트 · 대화상자 열기 — 화면마다 이름이 다르다(아래 표) |
| `?memo=0` | 노란 설명 메모 숨기기 |
| `?edit=1` | 구독 폼을 수정 모드로 |

## 파일

예시 데이터는 모두 지어낸 것이다(구독 이름 · 금액 · 환율).

| 파일 | 화면 | 시트 | DESIGN |
|---|---|---|---|
| [Flow.html](Flow.html) | 보드 — 흐름 · 상태 · PC를 한눈에 | | 1 · 2장 |
| [PcLayouts.html](PcLayouts.html) | 보드 — 배치 비교 8안: 지금 안(사이드바) · A · B · C · B+ · B2 · D · E · F | | 2장 |
| [LayoutE](desktop/LayoutE.desktop.html) · [HomeE.mobile.html](mobile/HomeE.mobile.html) | **홈 — 채택한 E 세로 피드**(PC 위쪽 메뉴 · 폰 탭 3개) | | 1 ~ 3장 |
| [LayoutA](desktop/LayoutA.desktop.html) · [LayoutB](desktop/LayoutB.desktop.html) · [LayoutC](desktop/LayoutC.desktop.html) | PC 배치 A 위쪽 메뉴 · B 타임라인 · C 카드 | `?view=subs` | 2장 |
| [HomeB.mobile.html](mobile/HomeB.mobile.html) | 폰 홈 — B안을 옮긴 것 | | 2장 |
| [LayoutBplus](desktop/LayoutBplus.desktop.html) · [HomeBplus.mobile.html](mobile/HomeBplus.mobile.html) | B+ — A의 숫자 세 개 + B의 타임라인 (PC · 폰 홈) | | 2장 |
| [LayoutB2](desktop/LayoutB2.desktop.html) · [HomeB2.mobile.html](mobile/HomeB2.mobile.html) | B2 — B + 문장 한 줄 (PC · 폰 홈) | | 2장 |
| [LayoutD](desktop/LayoutD.desktop.html) · [LayoutE](desktop/LayoutE.desktop.html) · [LayoutF](desktop/LayoutF.desktop.html) · 폰 [D](mobile/HomeD.mobile.html) · [E](mobile/HomeE.mobile.html) · [F](mobile/HomeF.mobile.html) | D 달력 칸 · E 세로 피드 · F 원형 시계 (같은 데이터 [month.js](month.js)) | | 2장 |
| [Login.mobile.html](mobile/Login.mobile.html) | 로그인 | | 1장 |
| [Home.mobile.html](mobile/Home.mobile.html) · [desktop](desktop/Home.desktop.html) | 홈(대시보드) | | 1장 |
| [Payments.mobile.html](mobile/Payments.mobile.html) · [desktop](desktop/Payments.desktop.html) | 결제(회차) | `confirm` · `confirm-fx` · `edit` | 1장 |
| [Subscriptions.mobile.html](mobile/Subscriptions.mobile.html) · [desktop](desktop/Subscriptions.desktop.html) | 구독 목록(PC는 상세와 두 칸) | | 1장 |
| [SubscriptionDetail.mobile.html](mobile/SubscriptionDetail.mobile.html) | 구독 상세 | `price` · `status` | 1장 |
| [SubscriptionForm.mobile.html](mobile/SubscriptionForm.mobile.html) | 구독 추가 · 수정 | | 1장 |
| [Settings.mobile.html](mobile/Settings.mobile.html) | 설정 | `password` | 1장 |
| [Categories.mobile.html](mobile/Categories.mobile.html) | 카테고리 | `add` · `delete` | 1장 |
| [PaymentMethods.mobile.html](mobile/PaymentMethods.mobile.html) | 결제수단 | | 1장 |
| [Backup.mobile.html](mobile/Backup.mobile.html) | 백업 · 가져오기 | | 1장 |

## 채택

| 무엇 | 상태 |
|---|---|
| 홈 배치 | **E 세로 피드 + 위쪽 메뉴 · 탭 3개 채택** (2026-12-02, [decisions/0008](../decisions/0008-home-feed-top-menu.md)). 거친 경로 — 사이드바가 SubLog 같고 딱딱하다 → B가 좋고 A의 숫자가 잘 읽힌다 → B+ → 조잡하다(같은 정보 세 번) → B2 → D · E · F도 보자 → 확장성 기준으로 E |
| 거친 와이어 — 시트 · 구독 · 설정 화면 | 사용자 검토 중 (2026-12-01 그림). 화면 내용은 그대로 쓴다 |
| **옛 안으로 남은 것** — `Home.mobile` · `Home.desktop` · `Payments.mobile` · `Payments.desktop`(화면째 · 시트만 쓴다) · `Subscriptions.desktop`(사이드바 · 두 칸), 그 밖의 폰 화면 아래쪽 탭 4개, [Flow.html](Flow.html) 1 · 2 · 6번 | 0008에 맞춰 다시 그릴 것. 그때까지 DESIGN 1 ~ 3장이 맞다 |
| 배치 비교 안 A · B · C · B+ · B2 · D · F | 채택 안 함 — 비교 기록으로 남긴다 |
| 디자인 시안 | 아직 없음 — M1 마지막 DESIGN 단계 |
