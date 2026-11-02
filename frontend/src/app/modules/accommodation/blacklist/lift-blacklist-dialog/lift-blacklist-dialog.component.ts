import { Component, inject, OnInit } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { BaseComponent } from '../../../../core/components/base-classes/base-component';
import { BlacklistApiService } from '../../../../api-services/blacklist/blacklist-api.service';
import {
  BLACKLIST_CATEGORY_KEYS,
  BLACKLIST_CONSTRAINTS,
  BLACKLIST_ERROR_KEYS,
  BlacklistCategory
} from '../../../../api-services/blacklist/blacklist-api.models';
import { ToasterService } from '../../../../core/services/toaster.service';

/** What the list passes in. */
export interface LiftBlacklistDialogData {
  id: number;
  studentName: string;
  studentEmail: string;
  category: BlacklistCategory;
  reason: string;
}

/**
 * Lift dialog: optional note, then the student is taken off the blacklist.
 * Closes with true when something changed (the list then reloads).
 */
@Component({
  selector: 'app-lift-blacklist-dialog',
  standalone: false,
  templateUrl: './lift-blacklist-dialog.component.html',
  styleUrl: './lift-blacklist-dialog.component.scss'
})
export class LiftBlacklistDialogComponent extends BaseComponent implements OnInit {
  data = inject<LiftBlacklistDialogData>(MAT_DIALOG_DATA);
  private dialogRef = inject(MatDialogRef<LiftBlacklistDialogComponent, boolean>);
  private fb = inject(FormBuilder);
  private api = inject(BlacklistApiService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);

  form!: FormGroup;
  noteMaxLength = BLACKLIST_CONSTRAINTS.liftNoteMaxLength;
  categoryKeys = BLACKLIST_CATEGORY_KEYS;

  /** true once the entry is lifted (also when someone else lifted it in the meantime). */
  private changed = false;

  ngOnInit(): void {
    this.form = this.fb.group({
      note: ['', [Validators.maxLength(this.noteMaxLength)]]
    });
  }

  onConfirm(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.isLoading) {
      return;
    }

    this.startLoading();

    this.api.lift(this.data.id, { note: this.form.value.note?.trim() || null }).subscribe({
      next: () => {
        this.stopLoading();
        this.toaster.success(this.translate.instant('BLACKLIST.LIFT_FORM.SUCCESS', { name: this.data.studentName }));
        this.dialogRef.close(true);
      },
      error: (err: HttpErrorResponse) => {
        const ruleKey = BLACKLIST_ERROR_KEYS[err.error?.code ?? ''];
        if (err.status === 409 && ruleKey) {
          this.changed = true; // already lifted by someone else: the list is out of date
          this.form.disable();
          this.stopLoading(this.translate.instant(ruleKey));
          return;
        }
        this.stopLoading(this.translate.instant('BLACKLIST.LIFT_FORM.ERROR_SAVE'));
        console.error('Lift blacklist entry error:', err);
      }
    });
  }

  onCancel(): void {
    this.dialogRef.close(this.changed);
  }
}
