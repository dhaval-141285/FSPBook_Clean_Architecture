import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { NewsFeedDto } from '../../core/models/api.models';
import { NewsService } from '../../core/services/news.service';
import { loading, toLoadState } from '../../core/utils/load-state';

@Component({
  selector: 'app-news-sidebar',
  imports: [DatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="news-sidebar">
      <div class="news-head">
        <span class="live-dot" aria-hidden="true"></span>
        <h2>Technology news</h2>
      </div>

      @let state = news();
      @if (state.status === 'loading') {
        <p class="news-message">Loading headlines…</p>
      } @else if (state.status === 'error') {
        <p class="news-message">{{ state.message }}</p>
      } @else {
        @let feed = state.data;
        @if (!feed.succeeded) {
          <p class="news-message">{{ feed.error }}</p>
        } @else if (feed.headlines.length === 0) {
          <p class="news-message">No technology headlines were returned.</p>
        } @else {
          <ol class="news-list">
            @for (headline of feed.headlines; track headline.url) {
              <li class="news-item">
                <a [href]="headline.url" target="_blank" rel="noopener noreferrer">{{ headline.title }}</a>
                <span class="news-source">
                  <strong>{{ headline.source }}</strong>
                  @if (headline.publishedAt) {
                    · <time [attr.datetime]="headline.publishedAt">{{ headline.publishedAt | date: 'd MMM yyyy, HH:mm' }}</time>
                  }
                </span>
              </li>
            }
          </ol>
        }
      }
    </div>
  `,
})
export class NewsSidebar {
  private readonly newsApi = inject(NewsService);

  protected readonly news = toSignal(toLoadState(this.newsApi.technology()), {
    initialValue: loading<NewsFeedDto>(),
  });
}
