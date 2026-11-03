import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { ProductsComponent } from './catalogs/products/products.component';
import { ProductsAddComponent } from './catalogs/products/products-add/products-add.component';
import { ProductsEditComponent } from './catalogs/products/products-edit/products-edit.component';
import { ProductCategoriesComponent } from './catalogs/product-categories/product-categories.component';
import {AdminOrdersComponent} from './orders/admin-orders.component';
import {AdminSettingsComponent} from './admin-settings/admin-settings.component';
import { RoomsComponent } from '../accommodation/rooms/rooms.component';
import { RoomUpsertComponent } from './accommodation/rooms/room-upsert/room-upsert.component';
import { UsersComponent } from './identity/users/users.component';
import { UserUpsertComponent } from './identity/users/user-upsert/user-upsert.component';
import { RoleShellComponent } from '../shared/components/role-shell/role-shell.component';
import { ContractsComponent } from '../accommodation/contracts/contracts.component';
import { MoveInComponent } from '../accommodation/contracts/move-in/move-in.component';
import { RoomDetailsComponent } from '../accommodation/room-details/room-details.component';
import { MonthlyChargesComponent } from '../accommodation/monthly-charges/monthly-charges.component';
import { PaymentsComponent } from '../accommodation/payments/payments.component';
import { AbsencesComponent } from '../accommodation/absences/absences.component';
import { BlacklistComponent } from '../accommodation/blacklist/blacklist.component';
import { BlacklistUpsertComponent } from '../accommodation/blacklist/blacklist-upsert/blacklist-upsert.component';
import { JobsComponent } from './jobs/jobs.component';

const routes: Routes = [
  {
    path: '',
    component: RoleShellComponent,
    data: { area: 'admin' },
    children: [
      // ROOMS
      {
        path: 'rooms',
        component: RoomsComponent,
        data: { canManage: true }, // New / Edit / Delete (reception sees the same list read-only)
      },
      {
        path: 'rooms/add',
        component: RoomUpsertComponent,
      },
      {
        path: 'rooms/:id/edit',
        component: RoomUpsertComponent,
      },
      // After 'rooms/add', otherwise "add" would be read as an ID
      {
        path: 'rooms/:id',
        component: RoomDetailsComponent,
      },

      // CONTRACTS (same pages as in the reception area)
      {
        path: 'contracts',
        component: ContractsComponent,
      },
      {
        path: 'contracts/move-in',
        component: MoveInComponent,
      },

      // MONTHLY CHARGES (same page as in the reception area)
      {
        path: 'charges',
        component: MonthlyChargesComponent,
      },

      // PAYMENTS (read-only, same page as in the reception area)
      {
        path: 'payments',
        component: PaymentsComponent,
      },

      // ABSENCES (read-only, same page as in the reception area)
      {
        path: 'absences',
        component: AbsencesComponent,
      },

      // BLACKLIST (same pages as in the reception area; only admin can delete)
      {
        path: 'blacklist',
        component: BlacklistComponent,
        data: { canDelete: true },
      },
      {
        path: 'blacklist/add',
        component: BlacklistUpsertComponent,
      },
      {
        path: 'blacklist/:id/edit',
        component: BlacklistUpsertComponent,
      },

      // USERS
      {
        path: 'users',
        component: UsersComponent,
      },
      {
        path: 'users/add',
        component: UserUpsertComponent,
      },
      {
        path: 'users/:id/edit',
        component: UserUpsertComponent,
      },

      // PRODUCTS
      {
        path: 'products',
        component: ProductsComponent,
      },
      {
        path: 'products/add',
        component: ProductsAddComponent,
      },
      {
        path: 'products/:id/edit',
        component: ProductsEditComponent,
      },

      // PRODUCT CATEGORIES
      {
        path: 'product-categories',
        component: ProductCategoriesComponent,
      },

      {
        path: 'orders',
        component: AdminOrdersComponent,
      },

      {
        path: 'settings',
        component: AdminSettingsComponent,
      },

      // BACKGROUND JOBS (job status page, admin only)
      {
        path: 'jobs',
        component: JobsComponent,
      },


      // default admin route → /admin/rooms
      {
        path: '',
        redirectTo: 'rooms',
        pathMatch: 'full',
      },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class AdminRoutingModule {}
