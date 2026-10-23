import {NgModule} from '@angular/core';

import {StudentRoutingModule} from './student-routing-module';
import {SharedModule} from '../shared/shared-module';


@NgModule({
  declarations: [],
  imports: [
    SharedModule,
    StudentRoutingModule
  ]
})
export class StudentModule { }
