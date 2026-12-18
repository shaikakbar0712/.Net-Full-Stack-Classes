import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { Auth } from '../services/auth/auth';

export const authGuard: CanActivateFn = (route, state) => {
  const auth = inject(Auth);
  const router = inject(Router);

  // Check whether the user is logged in
  if (!auth.isLoggedIn()) {
    return router.createUrlTree(['/login']);
  }

  // Get the required role from route data
  const requiredRole = route.data['role'];

  // Check the user's role
  if (requiredRole && auth.getRole() !== requiredRole) {
    return router.createUrlTree(['/unauthorized']);
  }

  return true;
};
