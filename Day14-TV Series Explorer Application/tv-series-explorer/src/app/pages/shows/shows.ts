import { Component, OnInit, ChangeDetectorRef, inject } from '@angular/core';

import { FormsModule } from '@angular/forms';

import { ShowService } from '../../services/show';
import { Show } from '../../models/show-model';
import { ShowCard } from '../../components/show-card/show-card';

@Component({
  selector: 'app-shows',
  imports: [FormsModule, ShowCard],
  templateUrl: './shows.html',
  styleUrl: './shows.css',
})
export class Shows implements OnInit {
  private showService = inject(ShowService);
  private cdr = inject(ChangeDetectorRef);

  allShows: Show[] = [];
  baseShows: Show[] = [];
  filteredShows: Show[] = [];

  searchText = '';
  selectedLanguage = '';
  selectedGenre = '';
  selectedRating = '';
  selectedStatus = '';

  languages: string[] = [];
  genres: string[] = [];

  loading = false;
  errorMessage = '';

  ngOnInit(): void {
    this.getAllShows();
  }

  getAllShows(): void {
    this.loading = true;
    this.errorMessage = '';
    this.cdr.markForCheck();

    this.showService.getAllShows().subscribe({
      next: (data) => {
        if (!Array.isArray(data)) {
          this.errorMessage = 'Invalid data received from API.';
          this.loading = false;
          this.cdr.markForCheck();
          return;
        }

        this.allShows = data;
        this.baseShows = data;

        this.languages = [
          ...new Set(data.map((show) => show.language).filter((value): value is string => !!value)),
        ].sort();

        this.genres = [...new Set(data.flatMap((show) => show.genres ?? []))].sort();

        this.applyFilters();

        this.loading = false;

        console.log('API Response:', data.length);
        console.log('Filtered Shows:', this.filteredShows.length);

        this.cdr.markForCheck();
      },

      error: (error) => {
        console.error('API Error:', error);

        this.errorMessage = 'Unable to load TV shows.';
        this.loading = false;

        this.cdr.markForCheck();
      },
    });
  }

  searchShows(): void {
    if (!this.searchText.trim()) {
      this.baseShows = this.allShows;
      this.applyFilters();
      return;
    }

    this.loading = true;
    this.errorMessage = '';
    this.cdr.markForCheck();

    this.showService.searchShows(this.searchText.trim()).subscribe({
      next: (data) => {
        this.baseShows = data.map((item) => item.show);

        this.applyFilters();

        this.loading = false;
        this.cdr.markForCheck();
      },

      error: (error) => {
        console.error('Search Error:', error);

        this.errorMessage = 'Unable to search TV shows.';
        this.loading = false;

        this.cdr.markForCheck();
      },
    });
  }

  applyFilters(): void {
    this.filteredShows = this.baseShows.filter((show) => {
      const languageMatch = !this.selectedLanguage || show.language === this.selectedLanguage;

      const genreMatch = !this.selectedGenre || (show.genres ?? []).includes(this.selectedGenre);

      const rating = show.rating?.average;

      const ratingMatch =
        !this.selectedRating ||
        (rating != null &&
          (this.selectedRating === 'high'
            ? rating >= 8
            : this.selectedRating === 'medium'
              ? rating >= 6 && rating < 8
              : rating < 6));

      const statusMatch = !this.selectedStatus || show.status === this.selectedStatus;

      return languageMatch && genreMatch && ratingMatch && statusMatch;
    });
  }

  clearFilters(): void {
    this.searchText = '';
    this.selectedLanguage = '';
    this.selectedGenre = '';
    this.selectedRating = '';
    this.selectedStatus = '';

    this.baseShows = this.allShows;
    this.applyFilters();
  }
}
