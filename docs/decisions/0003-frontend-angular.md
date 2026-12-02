# 0003. 프론트는 Angular 22(TypeScript 6.0) SPA + PWA로 한다

- 상태: 채택 (화면 재료 · 움직임 칸은 [0010](0010-ui-spartan-native-motion.md)이 정했다)
- 날짜: 2026-12-01

## 맥락
서버는 ASP.NET Core([0002](0002-server-aspnet-core.md))이고, 프론트는 폰(Android) · PC에서 같은 화면을 보는 반응형 SPA + PWA여야 한다(REQUIREMENTS F-10 · F-11). 로그인 뒤에 혼자 쓰는 앱이라 검색 노출 · 서버 렌더링은 필요 없다.

처음에는 React + Vite + TS를 제안했다. 그 근거가 "화면 재료(shadcn/ui · Magic UI · Aceternity)가 React 전용"이라는 전제였는데, 사용자가 전제를 다시 보자고 했다 — 프론트마다 React라 지겹고, 그 재료들은 나중에 써 봐도 된다(2026-12-01). 같은 대화에서 "예쁨은 라이브러리가 아니라 디자인 결정에서 온다, 라이브러리는 어려운 동작(접근성 · 키보드 · 포커스)을 사 오는 것"으로 정리했다.

## 결정
- 프론트는 **Angular 22**(SO 2025 18.2%, stack-research 메이저 층). 사용자 확정(2026-12-01).
- 버전(npm, 2026-12-01): `@angular/core` · `cli` · `build` 22.3.0. **TypeScript는 6.0** — `@angular/compiler-cli` · `@angular/build`의 peer가 `typescript >=6.0 <6.1`이라 TS 7은 못 쓴다.
- Angular에 들어 있는 것을 먼저 쓴다: 라우터 · 폼 · HttpClient · 인터셉터 · 시그널 · DI.
- PWA · 웹 푸시: **`@angular/service-worker` 22.3.0**. 웹 푸시용 `SwPush`(`requestSubscription` · `notificationClicks`)가 들어 있는 것을 패키지 타입 파일로 확인했다.
- 동작 부품: **`@angular/cdk` · `@angular/aria` 22.3.0**(모양 없이 동작 · 접근성만 주는 공식 패키지) + 우리 DESIGN 값을 입힌 Tailwind 4.3. `@angular/build`가 tailwindcss를 peer로 받는다. 모양을 다 갖춘 부품 모음(Angular Material · Spartan · PrimeNG)은 M1 DESIGN 뒤에 필요하면 본다.
- 움직임: CSS transition · View Transitions 먼저, 그 밖은 DESIGN에 "언제 · 무엇이 · 얼마나"를 적은 뒤 고른다(`@angular/animations` 22.3.0은 npm에서 폐기 표시가 없다).
- API 클라이언트: 백엔드 OpenAPI 문서에서 **Orval**(8.51.0, README가 Angular · Angular Query 출력을 든다)로 타입 · 서비스를 만든다. 대안 ng-openapi-gen 1.1.0. 실제 출력이 TS 6.0 · Angular 22와 맞는지는 M2에서 돌려 본다.
- 테스트: **Vitest**(`@angular/build` peer `vitest ^4.0.8 || ^5.0.0`, 최신 5.1.2).
- 차트(F-08 · F-15)는 M3에서 고른다. 후보 ng2-charts 11.0.0 + Chart.js 4.6.2 · ngx-echarts 22.0.0 + ECharts 6.1.0.
- 빌드한 프론트는 ASP.NET Core가 같은 도메인에서 내보낸다(CORS 없이, 쿠키 인증 — [0005](0005-auth-identity-cookie.md)).

## 검토한 대안
- **React 19.3 + Vite 8.4 + TS 7.0**: 부품 생태계가 가장 두껍지만 사용자가 지겹다고 했고, 고른 이유였던 화면 재료 전제가 빠졌다.
- **Vue 3.5**: 가볍게 새롭다. PWA · 푸시는 vite-plugin-pwa에 서비스 워커를 직접 짜야 하고, 구조는 Angular만큼 정해 주지 않는다.
- **Svelte 5 + SvelteKit 3.4**: cbt-journal에서 써 봐서 새롭지 않고, Kit 3.4.1 peer가 `typescript ^6.0.0`이다.
- **Blazor WebAssembly**: 백엔드와 언어가 같아 "새 프론트"가 아니고, Android에서 처음 받는 양이 크다 *(판단)*.
- **SolidJS 2.0**: JSX라 React와 생김새가 같다.
- **TanStack Angular Query**: 패키지 이름이 아직 `-experimental`이다. HttpClient + 시그널로 시작한다.

## 감수할 것
- 개념이 많다 — DI · 시그널 · RxJS · 데코레이터 · 템플릿 문법을 새로 배운다.
- 옛 방식(NgModule · zone.js · `*ngIf`)과 새 방식(standalone · zoneless · `@if`) 답이 검색 결과에 섞인다(stack-research major.md).
- TypeScript가 6.0에 묶인다 — Angular 메이저가 올라갈 때 같이 올린다. 메이저는 22부터 1년에 하나다(stack-research).
- 오프라인 보기(F-11)는 서비스 워커의 데이터 캐시 설정으로 해야 한다 — 어떤 API 응답을 얼마나 캐시할지 M4에서 정한다.
