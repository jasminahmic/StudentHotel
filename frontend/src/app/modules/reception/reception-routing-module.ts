import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { RoleShellComponent } from '../shared/components/role-shell/role-shell.component';
import { RoleHomeComponent } from '../shared/components/role-home/role-home.component';

const routes: Routes = [
  {
    path: '',
    component: RoleShellComponent,
    data: { titleKey: 'ROLES.RECEPTIONIST' },
    children: [
      {
        path: '',
        component: RoleHomeComponent,
        data: { icon: 'room_service', roleKey: 'ROLES.RECEPTIONIST', textKey: 'HOME.RECEPTION_TEXT' },
      },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class ReceptionRoutingModule { }
