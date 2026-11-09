import {NgModule} from '@angular/core';

import {PublicRoutingModule} from './public-routing-module';
import {PublicLayoutComponent} from './public-layout/public-layout.component';
import {LandingComponent} from './landing/landing.component';
import {RevealDirective} from './landing/reveal.directive';
import {SlideshowComponent} from './landing/slideshow/slideshow.component';
import {LandingHeroComponent} from './landing/landing-hero/landing-hero.component';
import {LandingContactComponent} from './landing/landing-contact/landing-contact.component';
import {SharedModule} from '../shared/shared-module';


@NgModule({
  declarations: [
    PublicLayoutComponent,
    LandingComponent,
    LandingHeroComponent,
    LandingContactComponent,
    RevealDirective,
    SlideshowComponent
  ],
  imports: [
    SharedModule,
    PublicRoutingModule,
  ]
})
export class PublicModule { }
