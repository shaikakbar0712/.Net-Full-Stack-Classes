import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class Auth {
  // Static user credentials
  users = [
    {
      email: 'admin@gmail.com',
      password: 'Admin@123',
      role: 'ADMIN',
      name: 'Admin',
    },
    {
      email: 'employee@gmail.com',
      password: 'Employee@123',
      role: 'EMPLOYEE',
      name: 'Employee',
    },
  ];

  // Login validation
  login(email: string, password: string): boolean {
    const user = this.users.find((u) => u.email === email && u.password === password);

    if (user) {
      localStorage.setItem('loggedUser', JSON.stringify(user));
      return true;
    }

    return false;
  }

  // Get logged-in user
  getUser() {
    const user = localStorage.getItem('loggedUser');

    return user ? JSON.parse(user) : null;
  }

  // Check authentication
  isLoggedIn(): boolean {
    return this.getUser() !== null;
  }

  // Get logged-in user role
  getRole(): string | null {
    return this.getUser()?.role || null;
  }

  // Logout
  logout(): void {
    localStorage.removeItem('loggedUser');
  }
}
