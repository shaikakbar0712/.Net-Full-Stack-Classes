import { Component, OnInit, ChangeDetectorRef, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { ShowService } from '../../services/show';
import { Episode } from '../../models/show-model';

@Component({
  selector: 'app-episodes',
  imports: [RouterLink],
  templateUrl: './episodes.html',
  styleUrl: './episodes.css',
})
export class Episodes implements OnInit {
  private route = inject(ActivatedRoute);
  private showService = inject(ShowService);
  private cdr = inject(ChangeDetectorRef);

  episodes: Episode[] = [];
  filteredEpisodes: Episode[] = [];

  seasons: number[] = [];
  selectedSeason = 'all';

  showId = 0;

  loading = true;
  errorMessage = '';

  ngOnInit(): void {
    this.showId = Number(this.route.snapshot.paramMap.get('id'));

    if (!this.showId || isNaN(this.showId)) {
      this.errorMessage = 'Invalid show ID.';
      this.loading = false;
      this.cdr.markForCheck();
      return;
    }

    this.getEpisodes();
  }

  getEpisodes(): void {
    this.loading = true;
    this.errorMessage = '';

    this.showService.getEpisodesByShowId(this.showId).subscribe({
      next: (data) => {
        this.episodes = data;

        this.seasons = [...new Set(data.map((episode) => episode.season))].sort((a, b) => a - b);

        this.applySeasonFilter();

        this.loading = false;
        this.cdr.markForCheck();

        console.log('Episodes:', data);
      },

      error: (error) => {
        console.error('Episodes API Error:', error);

        this.errorMessage = 'Unable to load episodes. Please try again.';
        this.loading = false;
        this.cdr.markForCheck();
      },
    });
  }

  applySeasonFilter(): void {
    if (this.selectedSeason === 'all') {
      this.filteredEpisodes = this.episodes;
    } else {
      this.filteredEpisodes = this.episodes.filter(
        (episode) => episode.season === Number(this.selectedSeason),
      );
    }
  }

  onSeasonChange(value: string): void {
    this.selectedSeason = value;
    this.applySeasonFilter();
  }
}
