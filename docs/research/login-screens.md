# 로그인 화면 조사

> **로그인 · 가입 시안(mockups `AuthStyles`)을 고르기 전에 찾아본 흐름 · 비슷한 앱 · 지침을 적는다** — 2026-12-06 조사.
> 시안은 [mockups/AuthStyles.html](../mockups/AuthStyles.html), 고른 결과는 DESIGN 3 · 4장이 원본이다.

## 1. 비슷한 앱 — 구독 관리 웹앱의 로그인

GitHub에서 "subscription tracker" · "subscription manager self-hosted"로 찾고(별 순), 로그인 화면 소스를 직접 읽었다(2026-12-06).

| 앱 | 규모 · 활동 | 로그인 화면 짜임 | 눈여겨볼 것 |
|---|---|---|---|
| [Wallos](https://github.com/ellite/Wallos) (PHP, GPL-3.0) | 별 8,953 · 2026-12-04 push | **두 칸**(`auth-split`): 왼쪽 브랜드 칸(로고 · 한 줄 문구 · 부제), 오른쪽 폼. 사용자 이름 · 비밀번호 · "로그인 유지" 체크박스 · 버튼 · (OIDC면) "또는" + SSO 버튼. 오류는 폼 아래 목록(메일 확인 대기 · 시도 너무 많음) | 한국어 문구가 들어 있다 — "정기 결제를 한눈에" / "구독과 지출을 확인하고, 다음 결제를 놓치지 마세요." / "로그인 유지 (30일)". 기간을 라벨에 적는다. 오른쪽 위 테마 전환 버튼 |
| [Subscription-Management](https://github.com/huhusmang/Subscription-Management) (React · shadcn) | 별 901 · 2025-11-14 push | **가운데 카드**(`Card` + 제목 + 설명), 칸 둘, 빨간 오류 글, 꽉 찬 버튼 | shadcn 기본값 그대로 — 우리 A와 같은 모양 |
| [SubTracker](https://github.com/Smile-QWQ/SubTracker) (Vue · Naive UI) | 별 140 · 2026-10-04 push | **가운데 카드**: 로고 이미지 + 제목 + 부제, 폼, 로그인 유지 체크박스 + 안내, 비밀번호 찾기 칸 | 체크박스 옆에 안내 한 줄 |

- 폰 앱(Subtrack · whatsub · SubEye 등 App Store 구독 관리 앱)은 대부분 기기 안에만 저장해 로그인이 없다 — 설명 페이지로 확인, 화면을 직접 보지 않음.
- 가계부 웹앱(Rocket Money · Monarch · YNAB)의 로그인 화면은 검색으로 찾지 못했다 — 확인 못 함.
- 내 레포 셋(2026-12-06): cbt-journal 두 칸(왼쪽 소개 · 기능 세 줄) + 카드 없음, PlayLedger 가운데 한 칸 + 색 타일 벽 + 카드 없음, Itinerail 두 칸(기차 창문) + 카드 없음.

## 2. 많이 쓰이는 짜임 · 흐름

- **세 가지가 대부분이다: 두 칸(split) · 모달 · 단순한 한 칸.** [Eleken, 50+ login page examples (2026-03-17 갱신)](https://eleken.co/blog-posts/login-page-examples)이 이렇게 묶는다. 실린 50개를 내가 다시 세면 두 칸 약 10 · 모달 약 10 · 가운데 카드나 한 칸 약 12, 나머지는 폰 화면 *(판단 — 내 분류)*. 두 칸의 왼쪽은 설명 · 제품 미리보기 · 후기, 모달은 다른 화면 위에 띄우는 쪽(가입 없이 둘러보는 서비스)이다.
- **흔한 흐름**: 소셜 · SSO · 패스키 · 메일 코드처럼 비밀번호 없는 길을 위에, 메일 먼저 받고 다음 칸을 여는 두 단계, 칸 바로 아래 오류, 어두운 테마, 브랜드 그림 — Eleken · [saasui.design 로그인 모음(77화면 · 67앱, 2026-12)](https://www.saasui.design/pattern/login) · [saasui 글(2026-06-20)](https://www.saasui.design/blog/saas-login-ux-patterns). saasui는 로그인을 "빼는 디자인"이라 하고 홍보 문구를 넣지 말라고 한다. 둘 다 업체 글이라 측정값은 아니다.
- **유리 재질**: Apple이 2025-06-09에 iOS 26 등 전체에 반투명 재질 "Liquid Glass"를 냈다([Apple Newsroom](https://www.apple.com/newsroom/2025/06/apple-introduces-a-delightful-and-elegant-new-software-design/)). 웹 로그인에서 흔하다는 자료는 찾지 못했다 — Eleken 50개 중 유리층은 1개(Universe, 폰).
- 이 앱에 해당 없는 것: 소셜 로그인 · 패스키 · 메일 코드(REQUIREMENTS 범위 밖), 모달(로그인해야 쓰는 앱이라 뒤에 보일 화면이 없다).

## 3. 지침 — web.dev "Sign-in form best practices"

[web.dev](https://web.dev/articles/sign-in-form-best-practices) (Sam Dutton, 갱신 날짜 안 보임)에서 우리 화면과 닿는 것:

- 칸 · 버튼을 화면 위쪽에 — 폰 자판이 버튼을 가리지 않게. 칸 위에 보이는 라벨, 자리 표시 글을 라벨로 쓰지 않는다. → 지금 구현 그대로.
- `autocomplete="username"` · `current-password`, 비밀번호 보기 버튼은 `type="button"` + 보인다고 알리는 `aria-label`. → 지금 구현 그대로.
- **"비밀번호 찾기" 링크는 비밀번호 칸 옆에**, 가입 링크는 눈에 띄게. → 지금은 셋을 폼 아래 한 줄에 모아 두었다(H 시안이 비밀번호 찾기를 칸 근처로 올린 모양).
- 버튼 글은 "로그인"처럼 구체적으로. 입력 전에 버튼을 막지 않는다(보낸 뒤 막는 것은 괜찮다). → 지금 구현 그대로.
- 누를 곳 44 × 44px 이상(W3C) · 48px(Apple 인용). → DESIGN 4장 44px.
- 흰 바탕 위 칸 테두리는 `#ccc`보다 진하게. → DESIGN 4장은 WCAG 부품 대비 3 기준으로 더 진하다.
- 로그인 유지 · 소셜 · 패스키는 다루지 않는다.

## 4. "로그인 유지" 기본값

- 자료끼리 갈린다: 기본으로 켜 두어도 된다 · 로그인을 적어도 14일은 기억하라(Baymard 인용) ↔ 공용 기기를 생각해 끈다(cbt-journal). Wallos는 끈 채로 "(30일)"을 라벨에 적는다. 출처는 검색 요약으로 봤고 원문을 읽지 않았다 — [Baymard](https://baymard.com/research-articles/simplifying-sign-in) · [SitePoint](https://www.sitepoint.com/3-rules-painless-account-ux-login-screens/) · [Crowdfavorite](https://crowdfavorite.com/insights/designing-better-login-forms/).
- 우리는 폰 PWA 때문에 켬(DESIGN 3장 *(판단)*). 기간을 라벨에 적을지는 쿠키 유지 기간(ARCHITECTURE 5장)을 보고 정한다.

## 5. 시안에 비춰 보면 *(판단)*

- **C(두 칸)** 가 비슷한 앱(Wallos)과 내 레포 둘(cbt-journal · Itinerail), 흔한 짜임 셋 중 하나와 모두 겹친다. 왼쪽 칸에 "무엇을 하는 앱인지"를 두는 것도 같다. 다른 점은 우리 왼쪽 칸이 문구가 아니라 피드 모형이라는 것.
- **H(정석)** 는 가운데 카드 + "비밀번호 찾기"를 칸 옆에 — web.dev 지침에 가장 가깝다. 비슷한 작은 앱 둘(Subscription-Management · SubTracker)도 이 모양.
- **E(유리)** 는 Apple 재질의 흐름이지만 웹 로그인에서 흔하다는 근거는 없다.
- 섞기: C의 두 칸 + H의 칸 옆 "비밀번호 찾기"가 두 근거를 다 따른다.
