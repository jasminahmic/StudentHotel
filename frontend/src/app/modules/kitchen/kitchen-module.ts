import {NgModule} from '@angular/core';

import {KitchenRoutingModule} from './kitchen-routing-module';
import {SharedModule} from '../shared/shared-module';


@NgModule({
  declarations: [],
  imports: [
    SharedModule,
    KitchenRoutingModule
  ]
})
export class KitchenModule { }
