
import { Directive, ElementRef, Input, OnChanges, Renderer2 } from '@angular/core';

@Directive({
  selector: '[appFlopMovies]',
  standalone: true
})
export class FlopMovies implements OnChanges {

  @Input() appFlopMovies: number = 0;

  constructor(
    private el: ElementRef,
    private renderer: Renderer2
  ) {}

  ngOnChanges() {
    // Check whether the movie rating is below 5
    if (this.appFlopMovies < 5) {
      this.renderer.setStyle(
        this.el.nativeElement,
        'background-color',
        '#f8d7da'
      );

      this.renderer.setStyle(
        this.el.nativeElement,
        'border',
        '2px solid red'
      );
    } else {
      // Remove the styles for ratings of 5 or above
      this.renderer.removeStyle(
        this.el.nativeElement,
        'background-color'
      );

      this.renderer.removeStyle(
        this.el.nativeElement,
        'border'
      );
    }
  }
}
