import { Injectable, Injector, inject } from '@angular/core';
import type { MatSnackBar, MatSnackBarConfig } from '@angular/material/snack-bar';
import { TranslateService } from '@ngx-translate/core';

type ToastType = 'success' | 'error' | 'warning' | 'info';

/**
 * Global toaster service for short messages (Material snackbar).
 * The look (dark teal card + coloured stripe per type) is in styles.scss: .snackbar-<type>.
 *
 * The snackbar code is loaded only when the first message is shown (dynamic import),
 * so Material's overlay/snackbar is not in the initial bundle (story #22).
 */
@Injectable({
  providedIn: 'root'
})
export class ToasterService {
  private injector = inject(Injector);
  private translate = inject(TranslateService);
  private snackBar?: Promise<MatSnackBar>;

  private defaultConfig: MatSnackBarConfig = {
    duration: 3000,
    horizontalPosition: 'end',
    verticalPosition: 'top'
  };

  success(message: string, duration?: number): void {
    this.show('success', message, duration);
  }

  error(message: string, duration?: number): void {
    this.show('error', message, duration);
  }

  warning(message: string, duration?: number): void {
    this.show('warning', message, duration);
  }

  info(message: string, duration?: number): void {
    this.show('info', message, duration);
  }

  /**
   * Message with its own button that stays until clicked (e.g. PWA "new version" -> Reload).
   */
  async action(message: string, actionLabel: string, onAction: () => void): Promise<void> {
    const snackBar = await this.loadSnackBar();
    snackBar
      .open(message, actionLabel, {
        horizontalPosition: 'center',
        verticalPosition: 'bottom',
        panelClass: ['snackbar-info']
      })
      .onAction()
      .subscribe(onAction);
  }

  private async show(type: ToastType, message: string, duration?: number): Promise<void> {
    const snackBar = await this.loadSnackBar();
    snackBar.open(message, this.translate.instant('COMMON.CLOSE'), {
      ...this.defaultConfig,
      duration: duration ?? this.defaultConfig.duration,
      panelClass: [`snackbar-${type}`]
    });
  }

  /** MatSnackBar is providedIn 'root', so after loading the code we take it from the injector. */
  private loadSnackBar(): Promise<MatSnackBar> {
    this.snackBar ??= import('@angular/material/snack-bar').then(m => this.injector.get(m.MatSnackBar));
    return this.snackBar;
  }
}
