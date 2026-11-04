import { effect, inject, Injectable, signal, untracked } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { Observable, Subject, firstValueFrom } from 'rxjs';
import { TranslateService } from '@ngx-translate/core';
import { AuthFacadeService } from '../auth/auth-facade.service';
import { ToasterService } from '../toaster.service';
import { NetworkStatusService } from './network-status.service';
import { offlineDb, SYNC_QUEUE_STORE } from './offline-db';
import { PaymentsApiService } from '../../../api-services/payments/payments-api.service';
import { MarkChargeAsPaidCommand, PAYMENT_ERROR_KEYS } from '../../../api-services/payments/payments-api.models';
import { ContractsApiService } from '../../../api-services/contracts/contracts-api.service';
import { MOVE_OUT_ERROR_KEYS, MoveOutCommand } from '../../../api-services/contracts/contracts-api.models';

/** The two reception actions that can be done offline. */
export type OfflineActionKind = 'mark-paid' | 'move-out';

/** One change made offline, waiting in IndexedDB until the connection is back. */
export interface OfflineQueueItem {
  id?: number;               // set by IndexedDB (auto-increment = the order of the changes)
  userId: number;            // only the user who made the change sends it
  kind: OfflineActionKind;
  entityId: number;          // charge id (mark-paid) or contract id (move-out)
  body: MarkChargeAsPaidCommand | MoveOutCommand;
  studentName: string;       // for the messages ("Cash payment - Ana Anić")
  createdAt: string;         // ISO date
}

/** Translation key that names an item in messages, per kind. */
const KIND_LABEL_KEYS: Record<OfflineActionKind, string> = {
  'mark-paid': 'PWA.KIND.MARK_PAID',
  'move-out': 'PWA.KIND.MOVE_OUT',
};

/** Business-rule codes (409) -> translated message, per kind. */
const RULE_ERROR_KEYS: Record<OfflineActionKind, Record<string, string>> = {
  'mark-paid': PAYMENT_ERROR_KEYS,
  'move-out': MOVE_OUT_ERROR_KEYS,
};

/**
 * Offline changes + sync for reception (story #18, PWA).
 *
 * - add(): the dialog (mark as paid / move-out) saves the change here when there is no connection.
 * - sync(): sends the waiting changes one by one, in the order they were made.
 *   It runs by itself when the browser is online again and after login, and from the "Sync now" button.
 * - The server still checks every rule when the change arrives. If it says no (e.g. the charge was
 *   paid online in the meantime, 409 "payments.already_paid"), the change is dropped and the
 *   translated reason is shown. The server is always right.
 * - The queue is kept per user and is NOT cleared on logout: a cash payment must never be lost.
 */
@Injectable({ providedIn: 'root' })
export class OfflineQueueService {
  private auth = inject(AuthFacadeService);
  private network = inject(NetworkStatusService);
  private paymentsApi = inject(PaymentsApiService);
  private contractsApi = inject(ContractsApiService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);

  private _pending = signal<OfflineQueueItem[]>([]);
  private _syncing = signal(false);

  /** Waiting changes of the logged-in user. */
  pending = this._pending.asReadonly();
  syncing = this._syncing.asReadonly();

  /** Emits after a sync changed something, so open pages reload their data. */
  readonly synced$ = new Subject<void>();

  constructor() {
    // When the user logs in/out or the connection comes back: reload the list, then try to send it
    effect(() => {
      const user = this.auth.currentUser();
      const online = this.network.online();
      untracked(() => {
        this.reload().then(() => {
          if (user && online) {
            this.sync();
          }
        });
      });
    });
  }

  /** Only reception works offline (see CLAUDE.md, task #18). */
  canQueue(): boolean {
    return this.auth.isReceptionist();
  }

  /** true when this charge/contract already has a change waiting (the page shows "Waiting to sync"). */
  isPending(kind: OfflineActionKind, entityId: number): boolean {
    return this._pending().some((i) => i.kind === kind && i.entityId === entityId);
  }

  async add(kind: OfflineActionKind, entityId: number, body: OfflineQueueItem['body'], studentName: string): Promise<void> {
    const user = this.auth.currentUser();
    if (!user) {
      throw new Error('Not logged in');
    }

    const item: OfflineQueueItem = {
      userId: user.userId,
      kind,
      entityId,
      body,
      studentName,
      createdAt: new Date().toISOString()
    };

    await offlineDb.put(SYNC_QUEUE_STORE, item);
    await this.reload();
  }

  /** Sends the waiting changes. Stops at the first one that cannot reach the server. */
  async sync(): Promise<void> {
    if (this._syncing() || !this.auth.currentUser()) {
      return;
    }

    this._syncing.set(true);
    let saved = 0;
    let changed = false;

    try {
      for (const item of await this.loadForCurrentUser()) {
        const result = await this.send(item);

        if (result === 'stop') {
          break; // still offline / server down / logged out: keep this and the rest for later
        }

        await offlineDb.delete(SYNC_QUEUE_STORE, item.id!);
        changed = true;
        if (result === 'saved') {
          saved++;
        }
      }
    } catch (e) {
      console.error('Offline sync failed', e);
    } finally {
      this._syncing.set(false);
      await this.reload();
    }

    if (saved > 0) {
      this.toaster.success(this.translate.instant('PWA.SYNCED', { count: saved }), 5000);
    }
    if (changed) {
      this.synced$.next();
    }
  }

  /**
   * Sends one change.
   * 'saved' = done, 'rejected' = the server said no (dropped, reason shown), 'stop' = try again later.
   */
  private async send(item: OfflineQueueItem): Promise<'saved' | 'rejected' | 'stop'> {
    try {
      await firstValueFrom(this.request(item));
      return 'saved';
    } catch (e) {
      const err = e as HttpErrorResponse;

      // 0 = no connection, 401 = login expired (the auth interceptor sends the user to login),
      // 5xx = server problem: none of these mean the change is wrong, so keep it
      if (err.status === 0 || err.status === 401 || err.status >= 500) {
        return 'stop';
      }

      // 400 (validation), 403, 404, 409 (business rule): the server will never accept it
      this.showRejected(item, err);
      return 'rejected';
    }
  }

  private request(item: OfflineQueueItem): Observable<void> {
    switch (item.kind) {
      case 'mark-paid':
        return this.paymentsApi.markAsPaid(item.entityId, item.body as MarkChargeAsPaidCommand);
      case 'move-out':
        return this.contractsApi.moveOut(item.entityId, item.body as MoveOutCommand);
    }
  }

  private showRejected(item: OfflineQueueItem, err: HttpErrorResponse): void {
    const code: string | undefined = err.error?.code;
    const ruleKey = code ? RULE_ERROR_KEYS[item.kind][code] : undefined;

    const what = this.translate.instant(KIND_LABEL_KEYS[item.kind], { student: item.studentName });
    const reason = this.translate.instant(ruleKey ?? 'PWA.SYNC_REJECTED_GENERIC');

    // Longer than a normal toast: the receptionist has to notice that something was not saved
    this.toaster.error(this.translate.instant('PWA.SYNC_REJECTED', { what, reason }), 10000);
    console.warn('Offline change rejected by the server', item, err);
  }

  private async loadForCurrentUser(): Promise<OfflineQueueItem[]> {
    const user = this.auth.currentUser();
    if (!user) {
      return [];
    }
    const all = await offlineDb.getAll<OfflineQueueItem>(SYNC_QUEUE_STORE);
    return all
      .filter((i) => i.userId === user.userId)
      .sort((a, b) => a.id! - b.id!);
  }

  private async reload(): Promise<void> {
    try {
      this._pending.set(await this.loadForCurrentUser());
    } catch (e) {
      console.warn('Could not read the offline queue', e);
      this._pending.set([]);
    }
  }
}
