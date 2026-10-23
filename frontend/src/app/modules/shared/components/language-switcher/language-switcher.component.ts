import { Component, inject } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';

/**
 * Small en/bs language menu. The choice is saved in localStorage ('language'),
 * which AppComponent reads on start.
 */
@Component({
  selector: 'app-language-switcher',
  standalone: false,
  templateUrl: './language-switcher.component.html',
  styleUrl: './language-switcher.component.scss',
})
export class LanguageSwitcherComponent {
  private translate = inject(TranslateService);

  languages = [
    { code: 'bs', name: 'Bosanski', flag: '🇧🇦' },
    { code: 'en', name: 'English', flag: '🇬🇧' },
  ];

  get currentLang(): string {
    return this.translate.currentLang || 'bs';
  }

  get current() {
    return this.languages.find((lang) => lang.code === this.currentLang);
  }

  switchLanguage(langCode: string): void {
    this.translate.use(langCode);
    localStorage.setItem('language', langCode);
  }
}
