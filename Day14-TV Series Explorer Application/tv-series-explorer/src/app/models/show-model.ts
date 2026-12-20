export interface Show {
  id: number;
  name: string;
  language: string | null;
  genres: string[];
  rating: {
    average: number | null;
  } | null;
  runtime: number | null;
  status: string;
  premiered: string | null;
  officialSite: string | null;
  image: {
    medium: string;
    original: string;
  } | null;
  summary: string | null;
}

export interface Episode {
  id: number;
  name: string;
  season: number;
  number: number | null;
  runtime: number | null;
  airdate: string | null;
  summary: string | null;
  image: {
    medium: string;
    original: string;
  } | null;
}

export interface ShowSearchResult {
  score: number;
  show: Show;
}
