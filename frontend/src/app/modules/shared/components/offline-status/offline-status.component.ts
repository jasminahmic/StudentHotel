import { Component, inject } from '@angular/core';
import { NetworkStatusService } from '../../../../core/services/offline/network-status.service';
import { OfflineQueueService } from '../../../../core/services/offline/offline-queue.service';

/**
 * Bar at the top of every role page (story #18, PWA). Shown only when something is special:
 * - offline (or the server cannot be reached) and the page shows saved data from <time>
 * - changes made offline are waiting to be sent ("2 waiting to sync" + "Sync now")
 */
@Component({
  selector: 'app-offline-status',
  standalone: false,
  templateUrl: './offline-status.component.html',
  styleUrl: './offline-status.component.scss'
})
export class OfflineStatusComponent {
  network = inject(NetworkStatusService);
  queue = inject(OfflineQueueService);

  onSyncNow(): void {
    this.queue.sync();
  }
}
