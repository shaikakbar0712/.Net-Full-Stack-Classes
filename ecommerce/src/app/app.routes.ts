import { Routes } from '@angular/router';
import { Register } from './pages/register/register';
import { Login } from './pages/login/login';
import { About } from './pages/about/about';
import { Contact } from './pages/contact/contact';
import { Products } from './pages/products/products';
import { Cart } from './pages/cart/cart';
import { Dashboard } from './pages/dashboard/dashboard';
import { Unauthorized } from './components/unauthorized/unauthorized';
import { userAuthGuard } from './guards/user-auth-guard';
import { NotFound } from './components/not-found/not-found';
import { Settings } from './pages/profile/settings/settings';
import { Component } from '@angular/core';
import { Privacy } from './pages/profile/privacy/privacy';
import { Theme } from './pages/profile/theme/theme';
import { Profile } from './pages/profile/profile';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: 'register', component: Register },
  { path: 'login', component: Login },
  { path: 'about', component: About },

  { path: 'contact', canActivate: [userAuthGuard], data: { role: ['user'] }, component: Contact },

  { path: 'product/:id', component: Products },
  { path: 'cart', component: Cart },
  {
    path: 'dashboard',
    canActivate: [userAuthGuard],
    data: { role: ['admin'] },
    component: Dashboard,
  },
  // protected ROUTE
  { path: 'unauthorized', component: Unauthorized },
  { path: '**', component: NotFound },

  {
    path: 'profile',
    children: [
      { path: 'settings', component: Settings },
      { path: 'privacy', component: Privacy },
      { path: 'theme', component: Theme },
    ],component:Profile
  },
];
