import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { RoleShellComponent } from '../shared/components/role-shell/role-shell.component';
import { RoleHomeComponent } from '../shared/components/role-home/role-home.component';
import { ContractsComponent } from '../accommodation/contracts/contracts.component';
import { MoveInComponent } from '../accommodation/contracts/move-in/move-in.component';
import { RoomDetailsComponent } from '../accommodation/room-details/room-details.component';
import { RoomsComponent } from '../accommodation/rooms/rooms.component';
import { MonthlyChargesComponent } from '../accommodation/monthly-charges/monthly-charges.component';
import { PaymentsComponent } from '../accommodation/payments/payments.component';
import { AbsencesComponent } from '../accommodation/absences/absences.component';
import { BlacklistComponent } from '../accommodation/blacklist/blacklist.component';
import { BlacklistUpsertComponent } from '../accommodation/blacklist/blacklist-upsert/blacklist-upsert.component';

const routes: Routes = [
  {
    path: '',
    component: RoleShellComponent,
    data: { area: 'reception' },
    children: [
      {
        path: '',
        component: RoleHomeComponent,
        data: { icon: 'room_service', roleKey: 'ROLES.RECEPTIONIST', textKey: 'HOME.RECEPTION_TEXT' },
      },
      // CONTRACTS (same pages as in the admin area)
      {
        path: 'contracts',
        component: ContractsComponent,
      },
      {
        path: 'contracts/move-in',
        component: MoveInComponent,
      },
      // ROOMS (read-only list: free beds; details with residents, move-out, history)
      {
        path: 'rooms',
        component: RoomsComponent,
      },
      {
        path: 'rooms/:id',
        component: RoomDetailsComponent,
      },
      // MONTHLY CHARGES (reception generates them each month)
      {
        path: 'charges',
        component: MonthlyChargesComponent,
        data: { canMarkPaid: true }, // "Mark as paid" for cash payments (admin cannot)
      },
      // PAYMENTS (read-only list; cash is recorded on the charges page)
      {
        path: 'payments',
        component: PaymentsComponent,
      },
      // ABSENCES (read-only: who is away)
      {
        path: 'absences',
        component: AbsencesComponent,
      },
      // BLACKLIST (add, edit, lift; delete is admin only)
      {
        path: 'blacklist',
        component: BlacklistComponent,
      },
      {
        path: 'blacklist/add',
        component: BlacklistUpsertComponent,
      },
      {
        path: 'blacklist/:id/edit',
        component: BlacklistUpsertComponent,
      },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class ReceptionRoutingModule { }
