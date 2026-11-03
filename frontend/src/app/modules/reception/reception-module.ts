import {NgModule} from '@angular/core';

import {ReceptionRoutingModule} from './reception-routing-module';
import {SharedModule} from '../shared/shared-module';
import {ContractsModule} from '../accommodation/contracts/contracts-module';
import {ReceptionDashboardComponent} from './reception-dashboard/reception-dashboard.component';
import {DashboardChartsComponent} from './reception-dashboard/dashboard-charts/dashboard-charts.component';
import {ChartComponent} from './reception-dashboard/chart/chart.component';


@NgModule({
  declarations: [
    ReceptionDashboardComponent,
    DashboardChartsComponent, // charts are for reception only (story #16)
    ChartComponent,
  ],
  imports: [
    SharedModule,
    ContractsModule,
    ReceptionRoutingModule
  ]
})
export class ReceptionModule { }
