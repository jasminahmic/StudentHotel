// src/app/core/guards/my-auth-guard.ts
import { inject } from '@angular/core';
import { CanActivateFn, ActivatedRouteSnapshot, Router } from '@angular/router';
import { CurrentUserService } from '../services/auth/current-user.service';

/**
 * Route guard for login and roles.
 * Rules are read from route data created with myAuthData(...).
 */
export const myAuthGuard: CanActivateFn = (route: ActivatedRouteSnapshot) => {
  const currentUser = inject(CurrentUserService);
  const router = inject(Router);

  const rules: MyAuthRouteData = route.data['auth'] ?? {};

  // Public route → let everyone in
  if (!rules.requireAuth) {
    return true;
  }

  // 1) Route needs login, but nobody is logged in → login page
  const user = currentUser.snapshot;
  if (!user) {
    return router.createUrlTree(['/auth/login']);
  }

  // 2) Logged in, but without the required role → user's own start page
  const missingRole =
    (rules.requireAdmin && !user.isAdmin) ||
    (rules.requireReceptionist && !user.isReceptionist) ||
    (rules.requireStudent && !user.isStudent) ||
    (rules.requireKitchenStaff && !user.isKitchenStaff);

  if (missingRole) {
    return router.createUrlTree([currentUser.getDefaultRoute()]);
  }

  return true;
};

export interface MyAuthRouteData {
  requireAuth?: boolean;
  requireAdmin?: boolean;
  requireReceptionist?: boolean;
  requireStudent?: boolean;
  requireKitchenStaff?: boolean;
}

export function myAuthData(data: MyAuthRouteData): { auth: MyAuthRouteData } {
  return { auth: data };
}
