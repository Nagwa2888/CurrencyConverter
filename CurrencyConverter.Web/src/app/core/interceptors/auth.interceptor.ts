import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { SessionService } from '../services/session.service';

export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const sessionService = inject(SessionService);
  const token = sessionService.token();

  let headers = request.headers;

  if (!headers.has('X-Correlation-ID')) {
    headers = headers.set('X-Correlation-ID', buildCorrelationId());
  }

  if (token) {
    headers = headers.set('Authorization', `Bearer ${token}`);
  }

  return next(request.clone({ headers })).pipe(
    catchError((error) => {
      if (Number(error?.status ?? 0) === 401) {
        sessionService.clearSession();
      }

      return throwError(() => error);
    })
  );
};

function buildCorrelationId(): string {
  if (typeof crypto !== 'undefined' && typeof crypto.randomUUID === 'function') {
    return crypto.randomUUID();
  }

  return `cc-${Date.now()}-${Math.random().toString(36).slice(2, 10)}`;
}
