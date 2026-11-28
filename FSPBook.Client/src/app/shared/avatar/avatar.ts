import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';

/** Round avatar with the person's initials and a colour derived from their id. */
@Component({
  selector: 'app-avatar',
  template: `{{ initials() }}`,
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: {
    class: 'avatar',
    'aria-hidden': 'true',
    '[class.avatar-xl]': 'large()',
    '[style.--hue]': 'hue()',
  },
})
export class Avatar {
  readonly name = input.required<string>();
  readonly seed = input.required<number>();
  readonly large = input(false);

  protected readonly initials = computed(() => {
    const parts = this.name().trim().split(/\s+/).filter(Boolean);
    if (parts.length === 0) {
      return '?';
    }
    const first = parts[0].charAt(0);
    const last = parts.length > 1 ? parts[parts.length - 1].charAt(0) : '';
    return (first + last).toUpperCase();
  });

  protected readonly hue = computed(() => (this.seed() * 47 + 200) % 360);
}
