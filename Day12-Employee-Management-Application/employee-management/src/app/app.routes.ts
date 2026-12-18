import { Routes } from '@angular/router';

import { Login } from './pages/login/login';
import { AdminDashboard } from './pages/admin/admin';
import { EmployeeList } from './pages/admin/employee-list/employee-list';
import { EmployeeDashboard } from './pages/employee-dashboard/employee-dashboard';
import { Unauthorized } from './components/unauthorized/unauthorized';

import { authGuard } from './guards/auth-guard';
export const routes: Routes = [
  // Public Route
  {
    path: 'login',
    component: Login,
  },

  // Admin Dashboard
  {
    path: 'admin/dashboard',
    component: AdminDashboard,
    canActivate: [authGuard],
    data: { role: 'ADMIN' },
  },

  // Admin Employee List
  {
    path: 'admin/employees',
    component: EmployeeList,
    canActivate: [authGuard],
    data: { role: 'ADMIN' },
  },

  // Employee Dashboard
  {
    path: 'employee/dashboard',
    component: EmployeeDashboard,
    canActivate: [authGuard],
    data: { role: 'EMPLOYEE' },
  },

  // Public Unauthorized Route
  {
    path: 'unauthorized',
    component: Unauthorized,
  },

  // Default Route
  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full',
  },

  // Wildcard Route
  {
    path: '**',
    redirectTo: 'login',
  },
];
