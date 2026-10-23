import { Component, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { AuthFacadeService } from '../../../../core/services/auth/auth-facade.service';

/**
 * Temporary start page for a role (reception, student, kitchen).
 * Later stories replace it with real pages (dashboard, "My charges", ...).
 *
 * Route data: { icon: 'room_service', roleKey: 'ROLES.RECEPTIONIST', textKey: 'HOME.RECEPTION_TEXT' }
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
