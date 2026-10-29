import {NgModule} from '@angular/core';

import {StudentRoutingModule} from './student-routing-module';
import {SharedModule} from '../shared/shared-module';
import { MyChargesComponent } from './my-charges/my-charges.component';


@NgModule({
  declarations: [
    MyChargesComponent,
  ],
  imports: [
    SharedModule,
    StudentRoutingModule
  ]
})
export class StudentModule { }
