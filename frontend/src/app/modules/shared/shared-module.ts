import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import {PaginatorBarComponent} from './components/paginator-bar/paginator-bar.component';
import {materialModules} from './material-modules';
import {FormsModule, ReactiveFormsModule} from '@angular/forms';
import {TranslatePipe} from '@ngx-translate/core';
import { ConfirmDialogComponent } from './components/confirm-dialog/confirm-dialog.component';
import {DialogHelperService} from './services/dialog-helper.service';
import { LoadingBarComponent } from './components/loading-bar/loading-bar.component';
import { TableSkeletonComponent } from './components/table-skeleton/table-skeleton.component';
import { LanguageSwitcherComponent } from './components/language-switcher/language-switcher.component';
import { RoleShellComponent } from './components/role-shell/role-shell.component';
import { RoleHomeComponent } from './components/role-home/role-home.component';
import { ChangePasswordDialogComponent } from './components/change-password-dialog/change-password-dialog.component';
import { OfflineStatusComponent } from './components/offline-status/offline-status.component';



@NgModule({
  declarations: [
    PaginatorBarComponent,
    ConfirmDialogComponent,
    TableSkeletonComponent,
    LanguageSwitcherComponent,
    RoleShellComponent,
    RoleHomeComponent,
    ChangePasswordDialogComponent,
    OfflineStatusComponent // story #18: offline bar in the role shell
  ],
  imports: [
    CommonModule,
    RouterModule,
    ReactiveFormsModule,
    FormsModule,
    TranslatePipe,
    LoadingBarComponent,
    ...materialModules
  ],
  providers: [
    DialogHelperService
  ],
  exports:[
    PaginatorBarComponent,
    CommonModule,
    ReactiveFormsModule,
    TranslatePipe,
    FormsModule,
    LoadingBarComponent,
    TableSkeletonComponent,
    LanguageSwitcherComponent,
    RoleShellComponent,
    RoleHomeComponent,
    materialModules
  ]
})
export class SharedModule { }
