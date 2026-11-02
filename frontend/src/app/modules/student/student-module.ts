import {NgModule} from '@angular/core';

import {StudentRoutingModule} from './student-routing-module';
import {SharedModule} from '../shared/shared-module';
import { MyChargesComponent } from './my-charges/my-charges.component';
import { MyAbsencesComponent } from './my-absences/my-absences.component';


@NgModule({
  declarations: [
    MyChargesComponent,
    MyAbsencesComponent,
  ],
  imports: [
    SharedModule,
    StudentRoutingModule
  ]
})
export class StudentModule { }
