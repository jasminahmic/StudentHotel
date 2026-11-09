import { Component, inject } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { PwaService } from './core/services/offline/pwa.service';
import { OfflineQueueService } from './core/services/offline/offline-queue.service';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  standalone: false,
  styleUrl: './app.component.scss'
})
export class AppComponent {
  // PWA (story #18): created at start-up, so the install event is not missed and
  // offline changes are synced on any page as soon as the connection is back
  private pwa = inject(PwaService);
  private offlineQueue = inject(OfflineQueueService);

  constructor(private translate: TranslateService) {
    this.translate.addLangs(['en', 'bs']);
    this.translate.setDefaultLang('bs');

    // Language from localStorage (set by the language switcher), Bosnian by default
    const savedLang = localStorage.getItem('language') || 'bs';

    this.translate.use(savedLang).subscribe({
      error: (error) => console.error('Error loading translations for ' + savedLang + ':', error)
    });
  }
}
