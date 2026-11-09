import { Component, inject } from '@angular/core';
import { AsyncPipe } from '@angular/common';
import {LoadingBarService} from '../../../../core/services/loading-bar.service';

@Component({
  selector: 'app-loading-bar',
  // Standalone, so the root AppModule can use it without importing the whole SharedModule
  // (and all of Angular Material) into the initial bundle (story #22).
  standalone: true,
  imports: [AsyncPipe],
  templateUrl: './loading-bar.component.html',
  styleUrl: './loading-bar.component.scss',
})
export class LoadingBarComponent {
  /**
   * Inject LoadingBarService to access loading state
   * Component subscribes to loading$ observable to show/hide bar
   */
  protected loadingBar = inject(LoadingBarService);
}
