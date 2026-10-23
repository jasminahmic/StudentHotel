import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { RoleShellComponent } from '../shared/components/role-shell/role-shell.component';
import { RoleHomeComponent } from '../shared/components/role-home/role-home.component';

// Start page only. Kitchen features (menus, meals, meal cards) belong to Member 3.
const routes: Routes = [
  {
    path: '',
    component: RoleShellComponent,
    data: { titleKey: 'ROLES.KITCHEN_STAFF' },
    children: [
      {
        path: '',
        component: RoleHomeComponent,
        data: { icon: 'restaurant', roleKey: 'ROLES.KITCHEN_STAFF', textKey: 'HOME.KITCHEN_TEXT' },
      },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class KitchenRoutingModule { }
