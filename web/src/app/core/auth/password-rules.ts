import {
  type PathKind,
  type SchemaPath,
  type SchemaPathRules,
  maxLength,
  minLength,
  pattern,
  required,
  validate,
} from '@angular/forms/signals';

// 서버 SpecialCharPasswordValidator와 같은 범위 ─ 공백을 뺀 ASCII 기호
const SPECIAL = /[!-\/:-@\[-`{-~]/;

type Field = SchemaPath<string, SchemaPathRules.Supported, PathKind.Child>;

// 새 비밀번호를 정하는 세 곳(가입 · 재설정 · 변경)이 같이 쓴다 ─ 문장은 서버와 같게 (0022)
export function newPasswordRules(password: Field, confirm: Field): void {
  required(password, { message: '비밀번호를 입력해 주세요.' });
  minLength(password, 12, { message: '비밀번호는 12 ~ 128자로 입력해 주세요.' });
  maxLength(password, 128, { message: '비밀번호는 12 ~ 128자로 입력해 주세요.' });
  pattern(password, SPECIAL, { message: '특수문자(!@#$ 등)를 1자 이상 넣어 주세요.' });
  // 두 칸 비교 ─ 비어 있어도 "일치하지 않습니다"
  validate(confirm, ({ value, valueOf }) =>
    value() === valueOf(password)
      ? undefined
      : { kind: 'mismatch', message: '비밀번호가 일치하지 않습니다.' },
  );
}
