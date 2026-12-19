
import { Directive, ElementRef, HostListener } from '@angular/core';

@Directive({
  selector: '[appMovieHighlight]',
  standalone: true
})
export class MovieHighlightDirective {

  originalColor: string;

  constructor(private el: ElementRef) {
    this.originalColor =
      getComputedStyle(this.el.nativeElement).backgroundColor;
  }

  @HostListener('mouseenter')
  onMouseEnter() {
    this.el.nativeElement.style.backgroundColor = '#fff3cd';
  }

  @HostListener('mouseleave')
  onMouseLeave() {
    this.el.nativeElement.style.backgroundColor =
      this.originalColor;
  }
}
