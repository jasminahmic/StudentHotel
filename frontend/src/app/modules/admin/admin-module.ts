import {NgModule} from '@angular/core';

import {AdminRoutingModule} from './admin-routing-module';
import {ProductsComponent} from './catalogs/products/products.component';
import {ProductsAddComponent} from './catalogs/products/products-add/products-add.component';
import {ProductsEditComponent} from './catalogs/products/products-edit/products-edit.component';
import {ProductCategoriesComponent} from './catalogs/product-categories/product-categories.component';
import {
  ProductCategoryUpsertComponent
} from './catalogs/product-categories/product-category-upsert/product-category-upsert.component';
import {AdminOrdersComponent} from './orders/admin-orders.component';
import {AdminSettingsComponent} from './admin-settings/admin-settings.component';
import {SharedModule} from '../shared/shared-module';
import { OrderDetailsDialogComponent } from './orders/admin-orders-details-dialog/order-details-dialog.component';
import { ChangeStatusDialogComponent } from './orders/change-status-dialog/change-status-dialog.component';
import { RoomUpsertComponent } from './accommodation/rooms/room-upsert/room-upsert.component';
import { UsersComponent } from './identity/users/users.component';
import { UserUpsertComponent } from './identity/users/user-upsert/user-upsert.component';
import { ContractsModule } from '../accommodation/contracts/contracts-module';
import { JobsComponent } from './jobs/jobs.component';
import { JobCardComponent } from './jobs/job-card/job-card.component';


@NgModule({
  declarations: [
    ProductsComponent,
    ProductsAddComponent,
    ProductsEditComponent,
    ProductCategoriesComponent,
    ProductCategoryUpsertComponent,
    AdminOrdersComponent,
    AdminSettingsComponent,
    OrderDetailsDialogComponent,
    ChangeStatusDialogComponent,
    RoomUpsertComponent,
    UsersComponent,
    UserUpsertComponent,
    JobsComponent,
    JobCardComponent,
  ],
  imports: [
    AdminRoutingModule,
    SharedModule,
    ContractsModule,
  ]
})
export class AdminModule { }
