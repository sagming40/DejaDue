# 0019. G1 테마는 Spartan 변수에 꽂고, 어둡게는 CSS 미디어 쿼리로, 빨강은 오류 · 되돌릴 수 없는 버튼에만, 글꼴은 npm에서 조각으로

- 상태: 채택
- 날짜: 2026-12-05

## 맥락
[0010](0010-ui-spartan-native-motion.md)은 G1 값을 helm CSS 변수에 꽂기로 했고, [DESIGN](../DESIGN.md) 4장은 글꼴의 라이선스 · 싣는 방법 · 용량을 M2로 미뤘다. 테마를 붙이며 소스로 확인한 것(npm · unpkg, 2026-12-05):

- `@spartan-ng/cli` 1.11.2 `init` 생성기는 `styles.css`에 Tailwind 층별 import + `@spartan-ng/brain/hlm-tailwind-preset.css` + `:root`(밝게) · `:root.dark`(어둡게) 변수를 쓰고, `package.json`에 `cn`을 더한다(이미 있으면 건너뜀).
- 프리셋은 `@custom-variant dark (&:is(.dark *))` — 어둡게가 `<html>`의 `.dark` 클래스로 켜진다. 그런데 F-13은 "시스템 따라가기"다.
- 변수 목록(shadcn 계열)에 `destructive-foreground`가 없다. DESIGN 4장에는 빨강이 없다.
- `pretendard` 1.3.9 · `@fontsource/noto-serif-kr` 5.3.1 모두 OFL-1.1이고, 글자 묶음별 파일(unicode-range)로 쪼개져 있다.

## 결정
(사용자 확정 2026-12-05)
- **어둡게 · 밝게는 CSS만**: 변수를 `:root`(밝게)와 `@media (prefers-color-scheme: dark) { :root }`(어둡게)에 두고, 프리셋 뒤에 `@custom-variant dark (@media (prefers-color-scheme: dark));`로 `dark:`를 덮는다. **겪음**(Tailwind 4.3.5 `compile`): 덮기 전 `.dark\:bg-primary:is(.dark *)` → 덮은 뒤 `@media (prefers-color-scheme: dark) { .dark\:bg-primary }`.
- **빨강을 하나 더한다** — 오류 글자와 되돌릴 수 없는 버튼(탈퇴 등)에만. 어둡게 `#F87171` · 밝게 `#B42318`, 위 글자 어둡게 `#090C12` · 밝게 흰색(`--destructive-foreground`를 따로 둔다 — 어둡게 빨강 위 흰 글자는 약 2.8). 밝게에서 호박색과 가까우니(둘 사이 1.21) **오류는 색만으로 알리지 않고 문장 · 아이콘을 같이** 둔다.
- **G1 → Spartan 변수**: 바탕 → `background`, 면 → `card` · `popover`, 글자 → `*-foreground`, 민트 → `primary` · `ring`, 입력칸 안 → `secondary` · `muted`, 흐린 글자 → `muted-foreground`, 선 → `border` · `accent` *(판단: 메뉴 위에 올린 칸이 면과 구분되게)*, 입력칸 테두리 → `input`, `radius` 12px. 차트 · 사이드바 변수는 지운다(차트는 M4).
- 변수 이름에 없는 값은 Tailwind `@theme`: 호박색 `missed`(위 글자 어둡게 `#090C12` · 밝게 흰색 *(판단)*) · 입력칸 안 `field` · 카테고리 `cat-*`는 `@theme inline`(변수를 가리켜 모드를 따라감), 모서리 `card` 18 · `sheet` 24 · `badge` 6과 글자 크기 7단계 · 명조 `--font-serif`는 `@theme`. Tailwind 기본 글자 크기는 helm이 써서 지우지 않는다.
- **글꼴은 npm 패키지를 `styles.css`에서 import** — `pretendard/dist/web/variable/pretendardvariable-dynamic-subset.css`(가변 굵기 하나), `@fontsource/noto-serif-kr/900.css`. 빌드가 쓴 조각만이 아니라 조각 전부(340개 · 10MB)를 `media/`에 복사하고, 브라우저는 화면에 나온 글자가 든 조각만 받는다.

## 검토한 대안
- **`index.html` 작은 스크립트로 `.dark` 붙이기**: Spartan 기본 방식이고 "직접 고르기"를 넣기 쉽다. 인라인 스크립트라 M6 CSP에 해시가 필요하고, 요구사항에 직접 고르기가 없다.
- **빨강 없이 오류도 글자색 + 아이콘만**: DESIGN "색을 더하지 않는다"에 충실하지만 탈퇴 버튼이 평범해 보인다.
- **글꼴 CDN**: 설치가 없지만 외부 요청이 생기고 오프라인 캐시(PWA)와 어긋난다 *(판단)*.

## 감수할 것
- 생성기가 쓴 `:root.dark` 대신 미디어 쿼리를 쓰므로, Spartan 문서 예제의 `.dark` 전환 코드는 그대로 쓸 수 없다. 직접 고르기(S 이상)를 넣게 되면 다시 본다.
- 밝게 입력칸 테두리 `#858FA0`은 면(흰색) 위 3.26 · 입력칸 안 위 3.04지만 **바탕 위에서는 2.88**이다 — 입력칸은 면(카드 · 시트) 위에 둔다(확인용 화면에서 잼).
- `@spartan-ng/cli`(개발용)가 nx · ts-morph · zod를 끌고 와 `npm audit` 경고 11건(high 2 — zod, 고친 판 없음)이 있다. 화면에 실리는 쪽(`--omit=dev`)은 0건. 생성기를 손으로 돌릴 때만 쓰니 그대로 둔다 *(판단)*. `npm audit fix`는 nx 버전을 cli와 어긋나게 할 수 있어 치지 않는다.
- Pretendard 마지막 릴리스는 2023-11이다(주간 받기 약 80만, 안정판으로 본다).
