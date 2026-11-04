import { inject, Injectable, signal } from '@angular/core';
import { SwUpdate, VersionReadyEvent } from '@angular/service-worker';
import { MatSnackBar } from '@angular/material/snack-bar';
import { TranslateService } from '@ngx-translate/core';
import { filter } from 'rxjs';

/** The browser event that lets us show our own "Install app" button (Chrome/Edge). */
interface BeforeInstallPromptEvent extends Event {
  prompt(): Promise<void>;
  userChoice: Promise<{ outcome: 'accepted' | 'dismissed' }>;
}

/**
 * Installing the app and app updates (story #18, PWA).
 *
 * - canInstall: true when the browser allows installing (it sends 'beforeinstallprompt');
 *   install() opens the browser's install dialog. Already installed -> the event never comes.
 * - When a new version was deployed, the service worker downloads it in the background
 *   (VERSION_READY) and we offer "Reload" to switch to it.
 * The service worker only runs in a production build (ServiceWorkerModule enabled: !isDevMode()).
 */
@Injectable({ providedIn: 'root' })
export class PwaService {
  private swUpdate = inject(SwUpdate);
  private snackBar = inject(MatSnackBar);
  private translate = inject(TranslateService);

  private installEvent: BeforeInstallPromptEvent | null = null;
  private _canInstall = signal(false);
  canInstall = this._canInstall.asReadonly();

  constructor() {
    window.addEventListener('beforeinstallprompt', (e) => {
      e.preventDefault(); // no mini-bar from the browser; we show our own button
      this.installEvent = e as BeforeInstallPromptEvent;
      this._canInstall.set(true);
    });

    window.addEventListener('appinstalled', () => {
      this.installEvent = null;
      this._canInstall.set(false);
    });

    if (this.swUpdate.isEnabled) {
      this.swUpdate.versionUpdates
        .pipe(filter((e): e is VersionReadyEvent => e.type === 'VERSION_READY'))
        .subscribe(() => this.offerReload());
    }
  }

  async install(): Promise<void> {
    if (!this.installEvent) {
      return;
    }
    await this.installEvent.prompt();
    await this.installEvent.userChoice;
    // The event can be used only once
    this.installEvent = null;
    this._canInstall.set(false);
  }

  private offerReload(): void {
    this.snackBar
      .open(this.translate.instant('PWA.UPDATE_AVAILABLE'), this.translate.instant('PWA.RELOAD'), {
        horizontalPosition: 'center',
        verticalPosition: 'bottom'
      })
      .onAction()
      .subscribe(() => document.location.reload());
  }
}
