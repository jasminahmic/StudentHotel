import { NgModule } from '@angular/core';

import { SharedModule } from '../../shared/shared-module';
import { ContractsComponent } from './contracts.component';
import { MoveInComponent } from './move-in/move-in.component';

/**
 * Contract pages, used by two areas: admin (/admin/contracts) and reception
 * (/reception/contracts). A component can be declared in only one module, so both
 * area modules import this one and add the routes to their own routing.
 */
@NgModule({
  declarations: [
    ContractsComponent,
    MoveInComponent,
  ],
  imports: [
    SharedModule,
  ],
  exports: [
    ContractsComponent,
    MoveInComponent,
  ]
})
export class ContractsModule { }
