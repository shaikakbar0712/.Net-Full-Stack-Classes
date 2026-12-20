import { Component, OnInit, ChangeDetectorRef, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { ShowService } from '../../services/show';
import { Show } from '../../models/show-model';

import { RatingStatusPipe } from '../../pipes/rating-status/rating-status-pipe';
import { RuntimeFormatPipe } from '../../pipes/runtime-format/runtime-format-pipe';
import { GenreFormatPipe } from '../../pipes/genre-format/genre-format-pipe';
import { ShowStatusPipe } from '../../pipes/show-status/show-status-pipe';

@Component({
  selector: 'app-show-details',
  imports: [RouterLink, RatingStatusPipe, RuntimeFormatPipe, GenreFormatPipe, ShowStatusPipe],
  templateUrl: './show-details.html',
  styleUrl: './show-details.css',
})
export class ShowDetails implements OnInit {
  private route = inject(ActivatedRoute);
  private showService = inject(ShowService);
  private cdr = inject(ChangeDetectorRef);

  show: Show | null = null;
  loading = true;
  errorMessage = '';

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));

    if (!id || isNaN(id)) {
      this.errorMessage = 'Invalid show ID.';
      this.loading = false;
      this.cdr.markForCheck();
      return;
    }

    this.getShowDetails(id);
  }

  getShowDetails(id: number): void {
    this.loading = true;
    this.errorMessage = '';

    this.showService.getShowById(id).subscribe({
      next: (data) => {
        this.show = data;
        this.loading = false;
        this.cdr.markForCheck();

        console.log('Show Details:', data);
      },

      error: (error) => {
        console.error('Show Details API Error:', error);

        this.errorMessage = 'Unable to load show details.';
        this.loading = false;
        this.cdr.markForCheck();
      },
    });
  }
}
