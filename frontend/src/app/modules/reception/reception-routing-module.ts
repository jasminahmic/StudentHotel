import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { RoleShellComponent } from '../shared/components/role-shell/role-shell.component';
import { RoleHomeComponent } from '../shared/components/role-home/role-home.component';
import { ContractsComponent } from '../accommodation/contracts/contracts.component';
import { MoveInComponent } from '../accommodation/contracts/move-in/move-in.component';

const routes: Routes = [
  {
    path: '',
    component: RoleShellComponent,
    data: { area: 'reception' },
    children: [
      {
        path: '',
        component: RoleHomeComponent,
        data: { icon: 'room_service', roleKey: 'ROLES.RECEPTIONIST', textKey: 'HOME.RECEPTION_TEXT' },
      },
      // CONTRACTS (same pages as in the admin area)
      {
        path: 'contracts',
        component: ContractsComponent,
      },
      {
        path: 'contracts/move-in',
        component: MoveInComponent,
      },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class ReceptionRoutingModule { }
