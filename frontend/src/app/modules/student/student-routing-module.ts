import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { RoleShellComponent } from '../shared/components/role-shell/role-shell.component';
import { RoleHomeComponent } from '../shared/components/role-home/role-home.component';
import { MyChargesComponent } from './my-charges/my-charges.component';

const routes: Routes = [
  {
    path: '',
    component: RoleShellComponent,
    data: { area: 'student' },
    children: [
      {
        path: '',
        component: RoleHomeComponent,
        data: { icon: 'school', roleKey: 'ROLES.STUDENT', textKey: 'HOME.STUDENT_TEXT' },
      },
      {
        path: 'charges',
        component: MyChargesComponent,
      },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class StudentRoutingModule { }
