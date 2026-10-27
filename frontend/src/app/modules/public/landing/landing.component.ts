import { Component, signal } from '@angular/core';

type LandingImage = 'hero' | 'room' | 'building';

/**
 * Public start page (route ''). Only static content, all texts come from i18n (LANDING.*).
 * Photos are plain files in public/images/landing/. If a photo is missing,
 * a styled placeholder is shown instead, so the page still looks finished.
 */
@Component({
  selector: 'app-landing',
  standalone: false,
  templateUrl: './landing.component.html',
  styleUrl: './landing.component.scss',
})
export class LandingComponent {
  images: Record<LandingImage, string> = {
    hero: 'images/landing/hero.jpg',
    room: 'images/landing/room.jpg',
    building: 'images/landing/building.jpg',
  };

  /** Images that failed to load (file not there yet) */
  private failedImages = signal<Set<LandingImage>>(new Set());

  features = [
    { icon: 'bed', key: 'ROOMS' },
    { icon: 'credit_card', key: 'PAYMENTS' },
    { icon: 'restaurant', key: 'MEALS' },
    { icon: 'luggage', key: 'ABSENCE' },
  ];

  aboutPoints = ['POINT_REMINDERS', 'POINT_RECEPTION', 'POINT_REPORTS', 'POINT_LANGUAGES'];

  steps = [
    { icon: 'assignment', key: 'APPLY' },
    { icon: 'mark_email_read', key: 'ACCOUNT' },
    { icon: 'key', key: 'MOVE_IN' },
    { icon: 'payments', key: 'PAY' },
  ];

  roles = [
    { icon: 'school', key: 'STUDENT' },
    { icon: 'support_agent', key: 'RECEPTION' },
    { icon: 'admin_panel_settings', key: 'ADMIN' },
    { icon: 'soup_kitchen', key: 'KITCHEN' },
  ];

  hasImage(image: LandingImage): boolean {
    return !this.failedImages().has(image);
  }

  onImageError(image: LandingImage): void {
    this.failedImages.update((failed) => new Set(failed).add(image));
  }

  scrollTo(sectionId: string): void {
    document.getElementById(sectionId)?.scrollIntoView({ behavior: 'smooth' });
  }
}
