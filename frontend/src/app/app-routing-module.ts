import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import {myAuthData, myAuthGuard} from './core/guards/my-auth-guard';

// Every role has its own lazy-loaded area. The guard sends a user without the role
// to their own start page (CurrentUserService.getDefaultRoute).
const routes: Routes = [
  {
    path: 'admin',
    canActivate: [myAuthGuard],
    data: myAuthData({ requireAuth: true, requireAdmin: true }),
    loadChildren: () =>
      import('./modules/admin/admin-module').then(m => m.AdminModule)
  },
  {
    path: 'reception',
    canActivate: [myAuthGuard],
    data: myAuthData({ requireAuth: true, requireReceptionist: true }),
    loadChildren: () =>
      import('./modules/reception/reception-module').then(m => m.ReceptionModule)
  },
  {
    path: 'student',
    canActivate: [myAuthGuard],
    data: myAuthData({ requireAuth: true, requireStudent: true }),
    loadChildren: () =>
      import('./modules/student/student-module').then(m => m.StudentModule)
  },
  {
    path: 'kitchen',
    canActivate: [myAuthGuard],
    data: myAuthData({ requireAuth: true, requireKitchenStaff: true }),
    loadChildren: () =>
      import('./modules/kitchen/kitchen-module').then(m => m.KitchenModule)
  },
  {
    path: 'auth',
    loadChildren: () =>
      import('./modules/auth/auth-module').then(m => m.AuthModule)
  },
  {
    path: '',
    loadChildren: () =>
      import('./modules/public/public-module').then(m => m.PublicModule)
  },
  // fallback 404
  { path: '**', redirectTo: '' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}
