import { Component, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { AuthFacadeService } from '../../../../core/services/auth/auth-facade.service';

/**
 * Temporary start page for a role (student, kitchen). Reception has its dashboard (#14).
 * Later stories replace it with real pages (dashboard, "My charges", ...).
 *
 * Route data: { icon: 'school', roleKey: 'ROLES.STUDENT', textKey: 'HOME.STUDENT_TEXT' }
 */
@Component({
  selector: 'app-role-home',
  standalone: false,
  templateUrl: './role-home.component.html',
  styleUrl: './role-home.component.scss',
})
export class RoleHomeComponent {
  private route = inject(ActivatedRoute);
  auth = inject(AuthFacadeService);

  icon: string = this.route.snapshot.data['icon'] ?? 'home';
  roleKey: string = this.route.snapshot.data['roleKey'] ?? '';
  textKey: string = this.route.snapshot.data['textKey'] ?? '';
}
