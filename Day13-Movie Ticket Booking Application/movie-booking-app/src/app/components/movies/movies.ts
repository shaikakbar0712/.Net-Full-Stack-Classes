import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Movie } from '../../movieType/movie-type';
import { MovieCard } from '../movie-card/movie-card';

@Component({
  selector: 'app-movies',
  standalone: true,
  imports: [CommonModule, FormsModule, MovieCard],
  templateUrl: './movies.html',
})
export class Movies {
  selectedLanguage: string = 'All';

  selectedStatus: string = 'All';

  showTimings: string[] = ['10:00 AM', '01:30 PM', '04:30 PM', '07:30 PM', '10:00 PM'];

  movies: Movie[] = [
    {
      movieId: 1,
      movieName: 'Pushpa 2',
      moviePoster: 'https://placehold.co/400x550/7c2d12/ffffff?text=Pushpa+2',
      language: 'Telugu',
      genre: 'action thriller',
      description:
        'Pushpa Raj continues his journey in the red sandalwood smuggling world while facing new challenges and powerful enemies.',
      releaseDate: '2024-12-05',
      duration: 200,
      ticketPrice: 300,
      discount: 20,
      rating: 8.5,
      availableSeats: 25,
      status: 'Now Showing',
    },

    {
      movieId: 2,
      movieName: 'Kalki 2898 AD',
      moviePoster: 'https://placehold.co/400x550/1e293b/ffffff?text=Kalki+2898+AD',
      language: 'Telugu',
      genre: 'science fiction',
      description:
        'A futuristic science fiction adventure set in a world where ancient mythology and advanced technology meet.',
      releaseDate: '2024-06-27',
      duration: 181,
      ticketPrice: 250,
      discount: 10,
      rating: 8.0,
      availableSeats: 15,
      status: 'Now Showing',
    },

    {
      movieId: 3,
      movieName: 'Devara',
      moviePoster: 'https://placehold.co/400x550/164e63/ffffff?text=Devara',
      language: 'Telugu',
      genre: 'action drama',
      description:
        'A fearless man protects his people and fights against powerful enemies in a coastal village.',
      releaseDate: '2024-09-27',
      duration: 178,
      ticketPrice: 220,
      discount: 15,
      rating: 4.5,
      availableSeats: 0,
      status: 'Housefull',
    },

    {
      movieId: 4,
      movieName: 'Salaar',
      moviePoster: 'https://placehold.co/400x550/292524/ffffff?text=Salaar',
      language: 'Telugu',
      genre: 'action thriller',
      description:
        'A powerful friendship and a dangerous promise bring two men into a world of violence and political conflict.',
      releaseDate: '2023-12-22',
      duration: 175,
      ticketPrice: 280,
      discount: 25,
      rating: 8.1,
      availableSeats: 40,
      status: 'Now Showing',
    },

    {
      movieId: 5,
      movieName: 'Jawan',
      moviePoster: 'https://placehold.co/400x550/7f1d1d/ffffff?text=Jawan',
      language: 'Hindi',
      genre: 'action thriller',
      description:
        'A man takes on a mission to correct social wrongs while confronting powerful people and revealing his identity.',
      releaseDate: '2023-09-07',
      duration: 169,
      ticketPrice: 200,
      discount: 10,
      rating: 7.5,
      availableSeats: 30,
      status: 'Now Showing',
    },

    {
      movieId: 6,
      movieName: 'Leo',
      moviePoster: 'https://placehold.co/400x550/713f12/ffffff?text=Leo',
      language: 'Tamil',
      genre: 'action thriller',
      description:
        'A quiet café owner faces a dangerous past when a group of criminals begins questioning his identity.',
      releaseDate: '2023-10-19',
      duration: 164,
      ticketPrice: 180,
      discount: 5,
      rating: 4.3,
      availableSeats: 12,
      status: 'Now Showing',
    },

    {
      movieId: 7,
      movieName: 'Avengers Endgame',
      moviePoster: 'https://placehold.co/400x550/1e3a8a/ffffff?text=Avengers+Endgame',
      language: 'English',
      genre: 'superhero action',
      description:
        'The Avengers reunite for one final mission to restore the universe after a devastating event.',
      releaseDate: '2026-12-25',
      duration: 181,
      ticketPrice: 350,
      discount: 0,
      rating: 8.8,
      availableSeats: 50,
      status: 'Coming Soon',
    },

    {
      movieId: 8,
      movieName: 'Interstellar',
      moviePoster: 'https://placehold.co/400x550/312e81/ffffff?text=Interstellar',
      language: 'English',
      genre: 'science fiction',
      description:
        'A group of explorers travels through a wormhole in search of a new home for humanity.',
      releaseDate: '2026-12-30',
      duration: 169,
      ticketPrice: 300,
      discount: 20,
      rating: 8.7,
      availableSeats: 35,
      status: 'Coming Soon',
    },
  ];

  get availableLanguages(): string[] {
    return [...new Set(this.movies.map((movie) => movie.language))];
  }

  get filteredMovies(): Movie[] {
    return this.movies.filter((movie) => {
      const languageMatch =
        this.selectedLanguage === 'All' || movie.language === this.selectedLanguage;

      const statusMatch = this.selectedStatus === 'All' || movie.status === this.selectedStatus;

      return languageMatch && statusMatch;
    });
  }

  selectedMovie: Movie | null = null;

  bookMovie(movie: Movie) {
    if (movie.availableSeats > 0 && movie.status === 'Now Showing') {
      movie.availableSeats--;

      this.selectedMovie = movie;

      if (movie.availableSeats === 0) {
        movie.status = 'Housefull';
      }
    }
  }

  resetFilters() {
    this.selectedLanguage = 'All';

    this.selectedStatus = 'All';
  }
}
