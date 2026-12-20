import { Component, Input } from '@angular/core';
import { RouterLink } from '@angular/router';

import { Show } from '../../models/show-model';

import { RatingStatusPipe } from '../../pipes/rating-status/rating-status-pipe';
import { RuntimeFormatPipe } from '../../pipes/runtime-format/runtime-format-pipe';
import { GenreFormatPipe } from '../../pipes/genre-format/genre-format-pipe';
import { ShortDescriptionPipe } from '../../pipes/short-description/short-description-pipe';
import { ShowStatusPipe } from '../../pipes/show-status/show-status-pipe';

@Component({
  selector: 'app-show-card',
  imports: [
    RouterLink,
    RatingStatusPipe,
    RuntimeFormatPipe,
    GenreFormatPipe,
    ShortDescriptionPipe,
    ShowStatusPipe,
  ],
  templateUrl: './show-card.html',
   styleUrl: './show-card.css',
})
export class ShowCard {
  @Input() show!: Show;
}
