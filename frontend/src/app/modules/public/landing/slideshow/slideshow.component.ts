import { Component, OnDestroy, OnInit, signal } from '@angular/core';

/** One photo in the slideshow; the caption is an i18n key under LANDING.SLIDESHOW.CAPTIONS. */
interface Slide {
  image: string;
  captionKey: string;
  icon: string; // shown on the placeholder if the photo is missing
}

/**
 * Slideshow (Carousel pattern) on the landing page.
 * Shows one photo at a time and moves to the next one every few seconds.
 * The visitor can use the arrows, the dots or the left/right keys; it loops at the ends.
 * Autoplay pauses while the mouse is over it (or it has keyboard focus), so it does not
 * change while someone is looking at a photo.
 * Photos are plain files in public/images/ - no backend is needed.
 */
@Component({
  selector: 'app-slideshow',
  standalone: false,
  templateUrl: './slideshow.component.html',
  styleUrl: './slideshow.component.scss',
})
export class SlideshowComponent implements OnInit, OnDestroy {
  /** Time between slides in autoplay (ms). */
  readonly intervalMs = 5000;

  slides: Slide[] = [
    { image: 'images/slideshow/building-outside.jpg', captionKey: 'BUILDING', icon: 'apartment' },
    {
      image: 'images/slideshow/building-outside-2.jpg',
      captionKey: 'ENTRANCE',
      icon: 'door_front',
    },
    { image: 'images/slideshow/double-room.jpg', captionKey: 'DOUBLE_ROOM', icon: 'king_bed' },
    { image: 'images/slideshow/double-room-2.jpg', captionKey: 'ROOM', icon: 'bed' },
    { image: 'images/slideshow/common-room.jpg', captionKey: 'COMMON_ROOM', icon: 'weekend' },
  ];

  /** Index of the slide that is shown now. */
  current = signal(0);

  /** Slides whose photo failed to load (they show a placeholder). */
  private failedImages = signal<Set<number>>(new Set());

  private timerId: ReturnType<typeof setInterval> | null = null;
  private paused = false;

  ngOnInit(): void {
    this.startAutoplay();
  }

  ngOnDestroy(): void {
    this.stopAutoplay();
  }

  next(): void {
    this.current.update((i) => (i + 1) % this.slides.length);
  }

  previous(): void {
    this.current.update((i) => (i - 1 + this.slides.length) % this.slides.length);
  }

  goTo(index: number): void {
    this.current.set(index);
  }

  // The visitor changed the slide: also start the 5 s count again,
  // so the next automatic change does not come right after the click.
  onPreviousClick(): void {
    this.previous();
    this.restartAutoplay();
  }

  onNextClick(): void {
    this.next();
    this.restartAutoplay();
  }

  onDotClick(index: number): void {
    this.goTo(index);
    this.restartAutoplay();
  }

  onKeydown(event: KeyboardEvent): void {
    if (event.key === 'ArrowRight') {
      this.onNextClick();
      event.preventDefault();
    } else if (event.key === 'ArrowLeft') {
      this.onPreviousClick();
      event.preventDefault();
    }
  }

  pause(): void {
    this.paused = true;
  }

  resume(): void {
    this.paused = false;
  }

  hasImage(index: number): boolean {
    return !this.failedImages().has(index);
  }

  onImageError(index: number): void {
    this.failedImages.update((failed) => new Set(failed).add(index));
  }

  private startAutoplay(): void {
    this.timerId = setInterval(() => {
      if (!this.paused) {
        this.next();
      }
    }, this.intervalMs);
  }

  private stopAutoplay(): void {
    if (this.timerId !== null) {
      clearInterval(this.timerId);
      this.timerId = null;
    }
  }

  private restartAutoplay(): void {
    this.stopAutoplay();
    this.startAutoplay();
  }
}
