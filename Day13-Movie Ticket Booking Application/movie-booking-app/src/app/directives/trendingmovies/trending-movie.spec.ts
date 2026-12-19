import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { TrendingMovieDirective } from './trending-movie';

@Component({
  standalone: true,
  imports: [TrendingMovieDirective],
  template: ` <div [appTrendingMovie]="rating">Movie Card</div> `,
})
class TestComponent {
  rating = 9;
}

describe('TrendingMovieDirective', () => {
  it('should create an instance', () => {
    const fixture = TestBed.createComponent(TestComponent);
    fixture.detectChanges();

    const element = fixture.nativeElement.querySelector('div');

    expect(element).toBeTruthy();
  });

  it('should apply gold border when rating is 8.5 or above', () => {
    const fixture = TestBed.createComponent(TestComponent);
    fixture.detectChanges();

    const element = fixture.nativeElement.querySelector('div');

    expect(element.style.border).toBe('3px solid gold');
  });

  it('should remove border when rating is below 8.5', () => {
    const fixture = TestBed.createComponent(TestComponent);

    fixture.componentInstance.rating = 7;
    fixture.detectChanges();

    const element = fixture.nativeElement.querySelector('div');

    expect(element.style.border).toBe('');
  });
});
