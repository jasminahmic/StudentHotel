import { Injectable, signal } from '@angular/core';

/**
 * Is the browser online? (story #18, PWA)
 * Listens to the browser's 'online' / 'offline' events and keeps the answer in a signal.
 *
 * savedDataFrom: set when a page was shown from the offline cache (the time that data was saved),
 * so the banner can say "showing saved data from 14:32". Cleared when the server answers again.
 */
@Injectable({ providedIn: 'root' })
export class NetworkStatusService {
  private _online = signal(navigator.onLine);
  private _savedDataFrom = signal<Date | null>(null);

  online = this._online.asReadonly();
  savedDataFrom = this._savedDataFrom.asReadonly();

  constructor() {
    window.addEventListener('online', () => this._online.set(true));
    window.addEventListener('offline', () => this._online.set(false));
  }

  /** A page is showing cached data; keep the oldest time, so the note is never too optimistic. */
  markShowingSavedData(savedAt: Date): void {
    const current = this._savedDataFrom();
    if (!current || savedAt < current) {
      this._savedDataFrom.set(savedAt);
    }
  }

  /** The server answered, so pages show live data again. */
  markServerReachable(): void {
    if (this._savedDataFrom()) {
      this._savedDataFrom.set(null);
    }
  }
}
