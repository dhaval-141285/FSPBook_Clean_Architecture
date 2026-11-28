import { HttpErrorResponse } from '@angular/common/http';

/** Turns an HTTP failure into a friendly message (uses the API's RFC 7807 "detail" when present). */
export function describeError(error: unknown): string {
  if (error instanceof HttpErrorResponse) {
    if (error.status === 0) {
      return 'Cannot reach the server. Check that the API is running.';
    }
    if (error.status === 429) {
      return 'Too many requests. Please wait a moment and try again.';
    }

    const body: unknown = error.error;
    if (typeof body === 'object' && body !== null) {
      const problem = body as { detail?: string; title?: string };
      if (problem.detail ?? problem.title) {
        return (problem.detail ?? problem.title) as string;
      }
    }
    return `The server returned an error (${error.status}).`;
  }
  return 'Something went wrong.';
}
