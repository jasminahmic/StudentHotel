import {NgModule} from '@angular/core';

import {AdminRoutingModule} from './admin-routing-module';
import {AdminSettingsComponent} from './admin-settings/admin-settings.component';
import {SharedModule} from '../shared/shared-module';
import { RoomUpsertComponent } from './accommodation/rooms/room-upsert/room-upsert.component';
import { UsersComponent } from './identity/users/users.component';
import { UserUpsertComponent } from './identity/users/user-upsert/user-upsert.component';
import { ContractsModule } from '../accommodation/contracts/contracts-module';
import { JobsComponent } from './jobs/jobs.component';
import { JobCardComponent } from './jobs/job-card/job-card.component';


@NgModule({
  declarations: [
    AdminSettingsComponent,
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
