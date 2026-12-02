# 0010. 화면 재료는 Spartan, 움직임은 브라우저 기본 기능으로 한다

- 상태: 채택
- 날짜: 2026-12-02

## 맥락
[0003](0003-frontend-angular.md)은 동작 부품을 `@angular/cdk` · `@angular/aria` + Tailwind로 시작하고, 모양까지 갖춘 부품 모음은 디자인을 정한 뒤 필요하면 보기로 했다. 움직임은 DESIGN에 "언제 · 무엇이 · 얼마나"를 적은 뒤 고르기로 했다. 디자인 방향은 [0009](0009-design-night-almanac.md) G1으로 정해졌다.

후보를 stack-research `topics/ui_components.md` · `animation_ui.md`에서 추리고, 같은 외화 확인 시트와 부품 낱개(고르기 · 날짜 · 스위치 · 알림)에 G1을 입혀 [mockups/Kit.html](../mockups/Kit.html)에 나란히 놓았다. 움직임 네 가지(오늘로 흐르기 · 빛 꺼짐 · 달 넘기기 · 시트 열기)는 같은 보드에서 브라우저 기본 기능과 Motion 스프링으로 실제로 돌려 비교했다.

이 앱에 필요한 부품: 아래 시트 · 대화상자 · 고르기 · 날짜 · 스위치 · 알림(되돌리기) · 분할 버튼.

## 결정
**화면 재료는 Spartan(`@spartan-ng/brain` + helm), 움직임은 브라우저 기본 기능.** (사용자 확정 2026-12-02)

- **Spartan** — 동작 · 접근성은 패키지 `@spartan-ng/brain`, 모양은 CLI(`@spartan-ng/cli`)가 내 프로젝트에 복사해 주는 Tailwind 코드(helm). 확인값(npm · GitHub · 공식 문서, 2026-12-02):
  - brain · cli 1.11.1(2026-11-30), peer `@angular/core >=21 <23` · `@angular/cdk >=21 <23` · `tailwindcss >=4`. MIT, 저장소 별 약 3천, 마지막 push 2026-12-01.
  - 공식 방침: 최신 Angular 메이저 둘을 지원한다 — 22는 2027-05까지.
  - brain 진입점에 sheet · drawer · dialog · alert-dialog · select · date-picker · calendar · switch · sonner(알림) · toggle-group이 있다.
  - 테마는 CSS 변수(`--background` · `--primary` · `--radius` …)다(공식 Theming 문서). G1 값은 [DESIGN.md](../DESIGN.md) 4장이 원본이고 그 값을 변수에 꽂는다.
  - brain이 `@angular/cdk`를 쓰므로 0003의 CDK는 그대로 들어온다. Spartan에 없거나 맞지 않는 부품은 CDK · `@angular/aria`로 직접 짠다.
- **폰의 확인 · 고치기 시트는 Sheet가 아니라 Drawer**로 만든다. 끌어 닫기가 brain Drawer 안에 들어 있다 — 소스(`spartan-ng-brain-drawer.mjs` 1.11.1)에 pointer 이벤트 추적, 닫힘 기준 `closeThreshold` 기본 0.25(입력값), 속도 기준 0.4가 있다. PC는 같은 내용을 대화상자로 띄운다(DESIGN 3장).
- **움직임은 브라우저 기본 기능**으로 한다. 움직임 라이브러리는 넣지 않는다.
  - 오늘로 흐르기: smooth scroll(`scrollIntoView` · `scrollTo`)
  - 빛 꺼짐: 클래스 바인딩 + CSS transition
  - 달 넘기기: View Transitions(`document.startViewTransition` 또는 라우터 `withViewTransitions()`)
  - 시트 · 대화상자 등장 · 퇴장: Angular 22의 `animate.enter` · `animate.leave` + CSS(`@starting-style`)
  - 움직임 줄이기 설정을 켠 기기에서는 길이를 0으로.
- **`@angular/animations`는 쓰지 않는다** — 0003을 쓸 때(2026-12-01)와 달리 지금은 npm에 폐기 표시가 있다(22.3.0 · 22.3.2: "Use `animate.enter` and `animate.leave` instead", 2026-12-02 확인).

## 검토한 대안
- **갑 CDK + `@angular/aria` + Tailwind만**: 남는 모양이 없고 접근성을 가장 깊이 배운다. 하지만 날짜 · 스위치 · 알림 · 시트 모양 부품이 없어 하나하나 직접 만들어야 한다. Spartan을 쓰면서 막히는 부품만 이 방식으로 내려간다.
- **병 Angular Material 22**: 부품이 다 있고 Angular와 버전이 같이 간다. G1을 입혀도 채운 입력칸(밑줄 · 떠오르는 라벨) · 알약 버튼 · 반전 색 알림이 남아 "Material 앱"으로 읽힌다 — 0009가 피하려던 흔한 모양이다. 씨앗 색에서 톤을 만들기 때문에 정확한 hex를 쓰려면 토큰을 하나씩 덮어야 한다.
- **PrimeNG 22.1.6**: 22부터 PrimeUI 라이선스다. 개인도 무료 Community 라이선스를 해마다 갱신하고 라이선스 키를 넣어야 한다(패키지 LICENSE.md). 공개 저장소라 키를 둘 곳이 마땅치 않다.
- **ng-zorro-antd 22.2.1**: Ant Design 모양이 강하다. **flowbite-angular 21.0.0**: peer가 Angular `<22`. **daisyUI 5.8.3**: CSS만이라 어디에나 얹히지만 G1과 겹쳐 쓸 이유가 적다 *(판단)*.
- **Motion 14.14 스프링**: 보드에서 돌려 봤다. 시트 · 달 넘기기에 튀는 맛을 더하지만 네 움직임 모두 브라우저 기본으로 된다. 처음에는 "끌어 닫기가 필요해지면 다시 보자"고 했는데, 끌어 닫기는 Drawer가 하므로 넣을 이유가 남지 않았다.
- GSAP · anime.js · AutoAnimate: 순서가 긴 연출 · 목록 추가 삭제용인데 이 앱에는 해당하는 움직임이 없다 *(판단)*.

## 감수할 것
- **작은 프로젝트다**(npm 주 16만, 별 3천). 막히면 공식 문서 · Discord · 소스가 주 자료다.
- Angular 23이 나오면 Spartan이 따라올 때까지 올리기를 기다린다(peer `<23`).
- helm은 복사한 코드라 Spartan 업데이트를 내가 챙긴다. 대신 폰에 맞게 높이(기본 36px) 등을 직접 고칠 수 있다.
- Drawer 끌어 닫기는 소스를 읽었을 뿐 돌려 보지 않았다 — 피드 스크롤과 끌기가 엉키지 않는지 M2에서 Drawer를 처음 붙일 때 실제 폰으로 본다.
- `withViewTransitions()`가 같은 화면 안의 `?month=` 이동에도 도는지는 확인하지 않았다 — 안 돌면 `document.startViewTransition`을 직접 부른다.
- 보드의 을 · 병 화면은 라이브러리를 깔아 띄운 것이 아니라 공식 데모 생김새를 G1 값으로 다시 그린 근사치다.
