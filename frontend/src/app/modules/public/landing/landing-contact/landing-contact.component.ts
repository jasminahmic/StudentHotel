import { Component } from '@angular/core';

/**
 * Contact / call-to-action band at the bottom of the landing page (section #contact).
 * A child of LandingComponent, so each component's styles stay under the size limit (story #22).
 */
@Component({
  selector: 'app-landing-contact',
  standalone: false,
  templateUrl: './landing-contact.component.html',
  styleUrl: './landing-contact.component.scss',
})
export class LandingContactComponent {}
