import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { ThemeService } from './core/services/theme.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './app.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { '(window:scroll)': 'onScroll()' },
})
export class App {
  protected readonly theme = inject(ThemeService);
  protected readonly scrolled = signal(false);
  protected readonly year = new Date().getFullYear();

  onScroll(): void {
    this.scrolled.set(window.scrollY > 8);
  }
}
