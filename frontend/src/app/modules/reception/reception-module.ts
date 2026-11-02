import {NgModule} from '@angular/core';

import {ReceptionRoutingModule} from './reception-routing-module';
import {SharedModule} from '../shared/shared-module';
import {ContractsModule} from '../accommodation/contracts/contracts-module';
import {ReceptionDashboardComponent} from './reception-dashboard/reception-dashboard.component';


@NgModule({
  declarations: [
    ReceptionDashboardComponent,
  ],
  imports: [
    SharedModule,
    ContractsModule,
    ReceptionRoutingModule
  ]
})
export class ReceptionModule { }
