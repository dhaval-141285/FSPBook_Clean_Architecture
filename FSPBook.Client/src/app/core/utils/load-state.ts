import { HttpErrorResponse } from '@angular/common/http';
import { Observable, catchError, map, of, startWith } from 'rxjs';
import { describeError } from './http-error';

/** The three states of a request, used by the templates with @if. */
export type LoadState<T> =
  | { readonly status: 'loading' }
  | { readonly status: 'error'; readonly message: string; readonly notFound: boolean }
  | { readonly status: 'ready'; readonly data: T };

export const loading = <T>(): LoadState<T> => ({ status: 'loading' });

/** Wraps a request: emits 'loading', then 'ready' with the data, or 'error' with a friendly message. */
export function toLoadState<T>(source: Observable<T>): Observable<LoadState<T>> {
  return source.pipe(
    map((data): LoadState<T> => ({ status: 'ready', data })),
    startWith(loading<T>()),
    catchError((error: unknown) =>
      of<LoadState<T>>({
        status: 'error',
        message: describeError(error),
        notFound: error instanceof HttpErrorResponse && error.status === 404,
      }),
    ),
  );
}
