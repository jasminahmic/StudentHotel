import { Component, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { AuthFacadeService } from '../../../../core/services/auth/auth-facade.service';

/**
 * Page frame for the reception, student and kitchen areas:
 * top bar (brand, area name, language, user, logout) + router outlet.
 *
 * Route data: { titleKey: 'ROLES.RECEPTIONIST' }
 */
@Component({
  selector: 'app-role-shell',
  standalone: false,
  templateUrl: './role-shell.component.html',
  styleUrl: './role-shell.component.scss',
})
export class RoleShellComponent {
  private route = inject(ActivatedRoute);
  auth = inject(AuthFacadeService);

  titleKey: string = this.route.snapshot.data['titleKey'] ?? '';
}
