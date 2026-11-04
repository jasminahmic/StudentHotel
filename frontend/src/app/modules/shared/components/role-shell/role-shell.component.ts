import { Component, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { BreakpointObserver } from '@angular/cdk/layout';
import { map } from 'rxjs';
import { AuthFacadeService } from '../../../../core/services/auth/auth-facade.service';
import { AppArea, AreaMenu, ROLE_MENUS } from '../../../../core/navigation/role-menus';
import { DialogHelperService } from '../../services/dialog-helper.service';
import { DialogButton } from '../../models/dialog-config.model';
import { MatDialog } from '@angular/material/dialog';
import { ChangePasswordDialogComponent } from '../change-password-dialog/change-password-dialog.component';
import { PwaService } from '../../../../core/services/offline/pwa.service';

/**
 * Page frame for every role area (admin, reception, student, kitchen):
 * top bar (brand, area name, install app, language, user menu with "change password", logout) + side menu + router outlet.
 * Under the top bar: the offline bar (app-offline-status, story #18).
 * On small screens the menu is hidden and opens with the menu button.
 *
 * Route data: { area: 'reception' } -> menu from ROLE_MENUS
 */
@Component({
  selector: 'app-role-shell',
  standalone: false,
  templateUrl: './role-shell.component.html',
  styleUrl: './role-shell.component.scss',
})
export class RoleShellComponent {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private dialogHelper = inject(DialogHelperService);
  private dialog = inject(MatDialog);
  auth = inject(AuthFacadeService);
  /** "Install app" button (story #18, PWA). */
  pwa = inject(PwaService);

  menu: AreaMenu = ROLE_MENUS[this.route.snapshot.data['area'] as AppArea];

  /** true on phones and small tablets: the menu slides over the page instead of staying open. */
  isSmallScreen = toSignal(
    inject(BreakpointObserver)
      .observe('(max-width: 959.98px)')
      .pipe(map((state) => state.matches)),
    { initialValue: false }
  );

  onChangePassword(): void {
    this.dialog.open(ChangePasswordDialogComponent, { width: '460px', maxWidth: '95vw' });
  }

  onLogout(): void {
    this.dialogHelper
      .confirm('SHELL.LOGOUT_TITLE', 'SHELL.LOGOUT_MESSAGE', undefined, 'logout')
      .subscribe((result) => {
        if (result?.button === DialogButton.YES) {
          this.router.navigate(['/auth/logout']);
        }
      });
  }
}
