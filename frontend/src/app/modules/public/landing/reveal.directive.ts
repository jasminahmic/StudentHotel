import { Directive, ElementRef, Input, OnDestroy, OnInit, inject } from '@angular/core';

/**
 * Fades an element in when it scrolls into view.
 * Usage: <div appReveal> or <div [appReveal]="150"> (delay in ms, for a staggered effect).
 * The look of .reveal / .revealed is global, in src/styles.scss.
 */
@Directive({
  selector: '[appReveal]',
  standalone: false,
})
export class RevealDirective implements OnInit, OnDestroy {
  private el = inject<ElementRef<HTMLElement>>(ElementRef);
  private observer?: IntersectionObserver;

  @Input('appReveal') delay: number | '' = 0;

  ngOnInit(): void {
    const element = this.el.nativeElement;

    // Old browser: just show the element
    if (!('IntersectionObserver' in window)) {
      return;
    }

    element.classList.add('reveal');
    element.style.transitionDelay = `${this.delay || 0}ms`;

    this.observer = new IntersectionObserver(
      (entries) => {
        if (entries.some((entry) => entry.isIntersecting)) {
          element.classList.add('revealed');
          this.observer?.disconnect(); // animate only once

          // After the fade-in, remove the delay so hover effects react at once
          setTimeout(() => (element.style.transitionDelay = ''), (Number(this.delay) || 0) + 800);
        }
      },
      { threshold: 0.15 }
    );
    this.observer.observe(element);
  }

  ngOnDestroy(): void {
    this.observer?.disconnect();
  }
}
