import { defineConfig } from 'orval';

export default defineConfig({
  dejadue: {
    // SERVER BUILD가 작성한 문서 ─ SERVER를 띄우지 않고 만든다
    input: { target: '../server/openapi/DejaDue.Api.json' },
    output: {
      client: 'angular',
      mode: 'tags-split', // TAGS마다 FOLDER 하나 (지금은 /auth)
      target: 'src/app/api/dejadue.ts',
      schemas: 'src/app/api/model', // REQUESTS · RESPONSES TYPE
      clean: true, // 사라진 ENDPOINT의 FILE도 지운다
      formatter: 'prettier', // .prettierrc로 정리 ─ 저장해도 변경되지 않는다
    },
  },
});
