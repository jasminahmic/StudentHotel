import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { RoleShellComponent } from '../shared/components/role-shell/role-shell.component';
import { RoleHomeComponent } from '../shared/components/role-home/role-home.component';
import { MyChargesComponent } from './my-charges/my-charges.component';
import { MyAbsencesComponent } from './my-absences/my-absences.component';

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
      {
        path: 'absences',
        component: MyAbsencesComponent,
      },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class StudentRoutingModule { }
