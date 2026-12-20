import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { ShowService } from '../../services/show';
import { Episode } from '../../models/show-model';
@Component({
  selector: 'app-episodes',
  imports: [RouterLink],
  templateUrl: './episodes.html',
})
export class Episodes implements OnInit {
  private route = inject(ActivatedRoute);
  private showService = inject(ShowService);

  episodes: Episode[] = [];
  filteredEpisodes: Episode[] = [];

  seasons: number[] = [];
  selectedSeason = 'all';

  showId = 0;
  showName = '';

  loading = true;
  errorMessage = '';

  ngOnInit(): void {
    this.showId = Number(this.route.snapshot.paramMap.get('id'));

    if (!this.showId) {
      this.errorMessage = 'Invalid show ID.';
      this.loading = false;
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
      },

      error: () => {
        this.errorMessage = 'Unable to load episodes. Please try again.';
        this.loading = false;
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
