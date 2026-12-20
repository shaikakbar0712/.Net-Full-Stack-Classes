import { Injectable, inject } from '@angular/core';

import { HttpClient } from '@angular/common/http';

import { Observable } from 'rxjs';

import { Show, Episode, ShowSearchResult } from './../models/show-model';

@Injectable({
  providedIn: 'root',
})
export class ShowService {
  private http = inject(HttpClient);

  private apiUrl = 'https://api.tvmaze.com';

  // Get all TV shows
  getAllShows(): Observable<Show[]> {
    return this.http.get<Show[]>(`${this.apiUrl}/shows?page=0`);
  }

  // Get show details by ID
  getShowById(id: number): Observable<Show> {
    return this.http.get<Show>(`${this.apiUrl}/shows/${id}`);
  }

  // Search TV shows by name
  searchShows(name: string): Observable<ShowSearchResult[]> {
    return this.http.get<ShowSearchResult[]>(
      `${this.apiUrl}/search/shows?q=${encodeURIComponent(name)}`,
    );
  }

  // Get episodes by show ID
  getEpisodesByShowId(id: number): Observable<Episode[]> {
    return this.http.get<Episode[]>(`${this.apiUrl}/shows/${id}/episodes`);
  }
}
