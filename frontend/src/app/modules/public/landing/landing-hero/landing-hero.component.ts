import { Component, signal } from '@angular/core';

/**
 * Hero of the landing page (section #home): title, text, buttons and a photo on the right.
 * A child of LandingComponent, so each component's styles stay under the 8 kB limit (story #22).
 * If public/images/landing/hero.jpg is missing, a styled placeholder is shown instead.
 */
@Component({
  selector: 'app-landing-hero',
  standalone: false,
  templateUrl: './landing-hero.component.html',
  styleUrl: './landing-hero.component.scss',
})
export class LandingHeroComponent {
  readonly heroImage = 'images/landing/hero.jpg';

  /** false when the photo file could not be loaded -> placeholder */
  readonly heroLoaded = signal(true);

  scrollTo(sectionId: string): void {
    document.getElementById(sectionId)?.scrollIntoView({ behavior: 'smooth' });
  }
}
