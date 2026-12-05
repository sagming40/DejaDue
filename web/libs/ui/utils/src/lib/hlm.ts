import { brnClasses, type BrnClassesOptions } from '@spartan-ng/brain/core';
import { type ClassValue } from 'cn';
import { createCn } from 'cn/config';

/**
 * Merges class values and resolves Tailwind CSS conflicts.
 *
 * To customize the merge (e.g. register custom theme values), create your own instance:
 *
 * @example
 * ```ts
 * import { createCn } from 'cn/config';
 *
 * export const hlm = createCn({
 *   extend: { classGroups: { 'font-size': [{ text: ['hero'] }] } },
 * });
 * ```
 */

// styles.css @theme에 더한 이름을 알려 줘야 크기 · 모서리로 인식하고 합친다
export const hlm = createCn({
  extend: {
    classGroups: {
      'font-size': [{ text: ['hero', 'day', 'heading', 'title', 'body', 'small', 'caption'] }],
      rounded: [{ rounded: ['card', 'sheet', 'badge'] }],
    },
  },
});

/**
 * This function dynamically adds and removes classes for a given element without requiring
 * the a class binding (e.g. `[class]="..."`) which may interfere with other class bindings.
 * The classes are merged with `hlm`.
 */
export function classes(
  computed: () => ClassValue[] | string,
  options: Omit<BrnClassesOptions, 'merge'> = {},
) {
  brnClasses(computed, { ...options, merge: hlm });
}
