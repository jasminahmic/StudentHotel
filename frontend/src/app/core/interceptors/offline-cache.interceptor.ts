import {
  HttpErrorResponse,
  HttpEvent,
  HttpInterceptorFn,
  HttpResponse
} from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, from, Observable, of, switchMap, tap, throwError } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthFacadeService } from '../services/auth/auth-facade.service';
import { NetworkStatusService } from '../services/offline/network-status.service';
import { API_CACHE_STORE, offlineDb } from '../services/offline/offline-db';

/** One saved GET response. */
interface CachedResponse {
  key: string;
  body: unknown;
  savedAt: string; // ISO date
}

/**
 * Offline reading for the reception pages (story #18, PWA).
 *
 * For a logged-in receptionist, every successful GET to our API is saved in IndexedDB.
 * When a GET fails because there is no connection (status 0 = no answer from the server),
 * the saved answer for the same URL is returned instead, so the page still shows the last data.
 *
 * - Only GET requests (reading). Changes are handled by OfflineQueueService.
 * - Key = "<userId>|<url with query>", so users never see each other's data.
 * - The cache is cleared on logout (AuthFacadeService.logout).
 * - A page that was never opened online has nothing saved, so it shows its normal error.
 */
export const offlineCacheInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthFacadeService);
  const network = inject(NetworkStatusService);

  const user = auth.currentUser();
  const isApiGet = req.method === 'GET' && req.url.startsWith(environment.apiUrl);

  if (!isApiGet || !user?.isReceptionist) {
    return next(req);
  }

  const key = `${user.userId}|${req.urlWithParams}`;

  return next(req).pipe(
    tap((event) => {
      if (event instanceof HttpResponse) {
        network.markServerReachable();
        const entry: CachedResponse = { key, body: event.body, savedAt: new Date().toISOString() };
        // Saving is "fire and forget": a full or blocked IndexedDB must not break the page
        offlineDb.put(API_CACHE_STORE, entry).catch((e) => console.warn('Offline cache save failed', e));
      }
    }),
    catchError((err) => {
      if (err instanceof HttpErrorResponse && err.status === 0) {
        return fromCache(key, err, network);
      }
      return throwError(() => err);
    })
  );
};

function fromCache(
  key: string,
  originalError: HttpErrorResponse,
  network: NetworkStatusService
): Observable<HttpEvent<unknown>> {
  return from(offlineDb.get<CachedResponse>(API_CACHE_STORE, key).catch(() => undefined)).pipe(
    switchMap((entry) => {
      if (!entry) {
        return throwError(() => originalError);
      }
      network.markShowingSavedData(new Date(entry.savedAt));
      return of(new HttpResponse({ status: 200, body: entry.body, url: originalError.url ?? undefined }));
    })
  );
}
