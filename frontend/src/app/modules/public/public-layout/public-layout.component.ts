import { Component, HostListener, inject } from '@angular/core';
import { CurrentUserService } from '../../../core/services/auth/current-user.service';

/**
 * Shell for public pages: top bar (brand, section links, language, login) + footer.
 * The page itself (landing) is shown in the router-outlet.
 * The top bar is fixed and transparent over the hero; it gets a white background after scrolling.
 */
@Component({
  selector: 'app-public-layout',
  standalone: false,
  templateUrl: './public-layout.component.html',
  styleUrl: './public-layout.component.scss',
})
export class PublicLayoutComponent {
  currentUser = inject(CurrentUserService);

  currentYear = new Date().getFullYear();

  scrolled = false;

  /** Section ids on the landing page (see landing.component.html). */
  sections = [
    { id: 'home', labelKey: 'LANDING.NAV.HOME' },
    { id: 'features', labelKey: 'LANDING.NAV.FEATURES' },
    { id: 'about', labelKey: 'LANDING.NAV.ABOUT' },
    { id: 'gallery', labelKey: 'LANDING.NAV.GALLERY' },
    { id: 'how-it-works', labelKey: 'LANDING.NAV.HOW_IT_WORKS' },
    { id: 'contact', labelKey: 'LANDING.NAV.CONTACT' },
  ];

  /** The section the visitor is looking at; its link is underlined. */
  activeSection = 'home';

  /** Logged-in user gets a link to their own start page instead of "Log in". */
  get myPageRoute(): string {
    return this.currentUser.getDefaultRoute();
  }

  @HostListener('window:scroll')
  onWindowScroll(): void {
    this.scrolled = window.scrollY > 24;

    // At the very bottom the last section (Contact) can't scroll up to the top bar, so mark it directly
    const atBottom = window.innerHeight + window.scrollY >= document.documentElement.scrollHeight - 2;
    if (atBottom) {
      this.activeSection = this.sections[this.sections.length - 1].id;
      return;
    }

    // Otherwise: the last section whose top has passed a line just under the top bar
    // (top bar is 72px; a clicked section stops right under it)
    const line = 72 + 100;
    let active = 'home';
    for (const section of this.sections) {
      const top = document.getElementById(section.id)?.getBoundingClientRect().top;
      if (top !== undefined && top <= line) {
        active = section.id;
      }
    }
    this.activeSection = active;
  }

  scrollTo(sectionId: string): void {
    document.getElementById(sectionId)?.scrollIntoView({ behavior: 'smooth' });
  }
}
