// JWT (disabled for now - the solution does not use authentication yet).
// To enable: uncomment this file, add `withInterceptors([authInterceptor])` to provideHttpClient() in app.config.ts,
// and store the token returned by the API's /auth/token endpoint (see the commented AuthController on the server).

// import { HttpInterceptorFn } from '@angular/common/http';
// import { environment } from '../../../environments/environment';
//
// export const TOKEN_KEY = 'fsp-access-token';
//
// /** Adds "Authorization: Bearer <token>" to requests sent to the FSPBook API. */
// export const authInterceptor: HttpInterceptorFn = (request, next) => {
//   const token = localStorage.getItem(TOKEN_KEY);
//
//   if (!token || !request.url.startsWith(environment.apiBaseUrl)) {
//     return next(request);
//   }
//
//   return next(request.clone({ setHeaders: { Authorization: `Bearer ${token}` } }));
// };
