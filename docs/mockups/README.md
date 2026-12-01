# 목업

> **화면 그림을 모아 두는 곳이다** — 지금은 M1 첫 조각인 거친 와이어(회색 상자)만 있다.
> 화면 목록 · 이동 · 화면별 규칙의 원본은 [DESIGN.md](../DESIGN.md), 목업은 그 결정을 보여 주는 참고 자료다. 형식은 전역 `docs-setup` 스킬 `assets/mockups.md`.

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
| [Login.mobile.html](Login.mobile.html) | 로그인 | | 1장 |
| [Home.mobile.html](Home.mobile.html) · [desktop](Home.desktop.html) | 홈(대시보드) | | 1장 |
| [Payments.mobile.html](Payments.mobile.html) · [desktop](Payments.desktop.html) | 결제(회차) | `confirm` · `confirm-fx` · `edit` | 1장 |
| [Subscriptions.mobile.html](Subscriptions.mobile.html) · [desktop](Subscriptions.desktop.html) | 구독 목록(PC는 상세와 두 칸) | | 1장 |
| [SubscriptionDetail.mobile.html](SubscriptionDetail.mobile.html) | 구독 상세 | `price` · `status` | 1장 |
| [SubscriptionForm.mobile.html](SubscriptionForm.mobile.html) | 구독 추가 · 수정 | | 1장 |
| [Settings.mobile.html](Settings.mobile.html) | 설정 | `password` | 1장 |
| [Categories.mobile.html](Categories.mobile.html) | 카테고리 | `add` · `delete` | 1장 |
| [PaymentMethods.mobile.html](PaymentMethods.mobile.html) | 결제수단 | | 1장 |
| [Backup.mobile.html](Backup.mobile.html) | 백업 · 가져오기 | | 1장 |

## 채택

| 무엇 | 상태 |
|---|---|
| 거친 와이어 — 화면 목록 · 탭 4개 · 이동 | 사용자 검토 중 (2026-12-01 그림) |
| 디자인 시안 | 아직 없음 — M1 마지막 DESIGN 단계 |
