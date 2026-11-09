import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { catchError, throwError } from 'rxjs';

/**
 * HTTP interceptor that logs every failed request to the browser console.
 *
 * It only LOGS: it does not show messages. Each page maps the error (e.g. a business-rule
 * code such as "contracts.room_full") to a translated text itself, because only the page
 * knows what the user was trying to do. The error is re-thrown so the page receives it.
 */
export const errorLoggingInterceptor: HttpInterceptorFn = (req, next) => {
  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      console.error('HTTP Error:', {
        url: req.url,
        method: req.method,
        status: error.status,
        statusText: error.statusText,
        message: error.message,
        error: error.error,
        timestamp: new Date().toISOString()
      });

      return throwError(() => error);
    })
  );
};
