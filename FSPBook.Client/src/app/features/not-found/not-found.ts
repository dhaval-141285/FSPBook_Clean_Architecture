import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-not-found',
  imports: [RouterLink],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="empty-state">
      <div class="empty-icon" aria-hidden="true">🧭</div>
      <h1>Page not found</h1>
      <p>The page you are looking for does not exist.</p>
      <a class="btn btn-brand" routerLink="/">Back to home</a>
    </div>
  `,
})
export class NotFound {}
