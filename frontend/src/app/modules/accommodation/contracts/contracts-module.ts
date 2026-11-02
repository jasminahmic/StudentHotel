import { NgModule } from '@angular/core';

import { SharedModule } from '../../shared/shared-module';
import { ContractsComponent } from './contracts.component';
import { MoveInComponent } from './move-in/move-in.component';
import { MoveOutDialogComponent } from './move-out-dialog/move-out-dialog.component';
import { RoomDetailsComponent } from '../room-details/room-details.component';
import { RoomsComponent } from '../rooms/rooms.component';
import { MonthlyChargesComponent } from '../monthly-charges/monthly-charges.component';
import { GenerateChargesDialogComponent } from '../monthly-charges/generate-charges-dialog/generate-charges-dialog.component';
import { MarkPaidDialogComponent } from '../monthly-charges/mark-paid-dialog/mark-paid-dialog.component';
import { PaymentsComponent } from '../payments/payments.component';
import { AbsencesComponent } from '../absences/absences.component';
import { BlacklistComponent } from '../blacklist/blacklist.component';
import { BlacklistUpsertComponent } from '../blacklist/blacklist-upsert/blacklist-upsert.component';
import { LiftBlacklistDialogComponent } from '../blacklist/lift-blacklist-dialog/lift-blacklist-dialog.component';

/**
 * Accommodation pages used by two areas: admin and reception (rooms list,
 * room details, contracts list, move-in, move-out dialog, monthly charges, payments, absences,
 * blacklist). A component can be declared in only one
 * module, so both area modules import this one and add the routes to their own routing.
 */
@NgModule({
  declarations: [
    ContractsComponent,
    MoveInComponent,
    MoveOutDialogComponent,
    RoomDetailsComponent,
    RoomsComponent,
    MonthlyChargesComponent,
    GenerateChargesDialogComponent,
    MarkPaidDialogComponent,
    PaymentsComponent,
    AbsencesComponent,
    BlacklistComponent,
    BlacklistUpsertComponent,
    LiftBlacklistDialogComponent,
  ],
  imports: [
    SharedModule,
  ],
  exports: [
    ContractsComponent,
    MoveInComponent,
    RoomDetailsComponent,
    RoomsComponent,
    MonthlyChargesComponent,
    PaymentsComponent,
    AbsencesComponent,
    BlacklistComponent,
    BlacklistUpsertComponent,
  ]
})
export class ContractsModule { }
