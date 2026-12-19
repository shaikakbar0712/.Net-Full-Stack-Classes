import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';

import { Movie } from '../../movieType/movie-type';

import { MovieHighlightDirective } from '../../directives/moviehighlights/movie-highlight';

import { TrendingMovieDirective } from '../../directives/trendingmovies/trending-movie';

import { DiscountPipe } from '../../pipes/discount/discount-pipe';

import { MovieDurationPipe } from '../../pipes/movieDuration/movie-duration-pipe';
import { FormsModule } from '@angular/forms';
import { FlopMovies } from '../../directives/flopmovies/flop-movies';

@Component({
  selector: 'app-movie-card',
  standalone: true,

  imports: [
    CommonModule,
    MovieHighlightDirective,
    TrendingMovieDirective,
    DiscountPipe,
    MovieDurationPipe,
    FormsModule,
    FlopMovies
  ],

  templateUrl: './movie-card.html',
})
export class MovieCard {
  @Input() movie!: Movie;

  @Input() showTimings: string[] = [];

  @Output() book = new EventEmitter<Movie>();

  selectedTiming: string = '10:00 AM';

  bookTicket() {
    this.book.emit(this.movie);
  }

  get ratingColor(): string {
    if (this.movie.rating >= 8) {
      return 'green';
    } else if (this.movie.rating >= 5) {
      return 'orange';
    } else {
      return 'red';
    }
  }
}
