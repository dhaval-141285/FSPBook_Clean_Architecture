import { ChangeDetectionStrategy, Component, inject, input } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { switchMap } from 'rxjs';
import { PagedResult, PostDto } from '../../core/models/api.models';
import { PostsService } from '../../core/services/posts.service';
import { loading, toLoadState } from '../../core/utils/load-state';
import { PostCard } from '../../shared/post-card/post-card';
import { NewsSidebar } from './news-sidebar';

const PAGE_SIZE = 10;

const toPageNumber = (value: unknown): number => {
  const page = Number(value);
  return Number.isInteger(page) && page >= 1 ? page : 1;
};

@Component({
  selector: 'app-home',
  imports: [RouterLink, PostCard, NewsSidebar],
  templateUrl: './home.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Home {
  private readonly postsApi = inject(PostsService);

  /** Bound from the ?page= query string (withComponentInputBinding). */
  readonly page = input(1, { transform: toPageNumber });

  protected readonly posts = toSignal(
    toObservable(this.page).pipe(switchMap((page) => toLoadState(this.postsApi.list(page, PAGE_SIZE)))),
    { initialValue: loading<PagedResult<PostDto>>() },
  );

  protected readonly placeholders = [1, 2, 3];
}
