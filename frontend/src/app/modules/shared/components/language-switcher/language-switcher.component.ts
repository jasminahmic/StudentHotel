import { Component, Input, inject } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';

/**
 * BS | EN pill switch (segmented control). One click changes the language;
 * a white "thumb" slides under the active one.
 * The choice is saved in localStorage ('language'), which AppComponent reads on start.
 *
 * tone: 'light' on light pages (landing, login), 'dark' on the teal role toolbar.
 */
@Component({
  selector: 'app-language-switcher',
  standalone: false,
  templateUrl: './language-switcher.component.html',
  styleUrl: './language-switcher.component.scss',
  host: { '[class.on-dark]': "tone === 'dark'" },
})
export class LanguageSwitcherComponent {
  private translate = inject(TranslateService);

  @Input() tone: 'light' | 'dark' = 'light';

  // Language names stay in their own language (the usual pattern for language pickers)
  languages = [
    { code: 'bs', name: 'Bosanski' },
    { code: 'en', name: 'English' },
  ];

  get currentLang(): string {
    return this.translate.currentLang || 'bs';
  }

  /** Position of the active language: moves the sliding thumb. */
  get activeIndex(): number {
    return Math.max(0, this.languages.findIndex((lang) => lang.code === this.currentLang));
  }

  switchLanguage(langCode: string): void {
    if (langCode === this.currentLang) return;
    this.translate.use(langCode);
    localStorage.setItem('language', langCode);
  }
}
