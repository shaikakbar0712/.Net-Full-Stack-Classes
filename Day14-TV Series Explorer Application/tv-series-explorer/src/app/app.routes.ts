import { Routes } from '@angular/router';

import { Home } from './pages/home/home';
import { Shows } from './pages/shows/shows';
import { ShowDetails } from './pages/show-details/show-details';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'home',
    pathMatch: 'full',
  },

  {
    path: 'home',
    component: Home,
  },

  {
    path: 'shows',
    component: Shows,
  },

  {
    path: 'shows/:id',
    component: ShowDetails,
  },
];
