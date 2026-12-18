import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';

import { Auth } from '../../services/auth/auth';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './header.html',
})
export class Header {
  constructor(
    public auth: Auth,
    private router: Router,
  ) {}

  logoutUser() {
    this.auth.logout();

    this.router.navigate(['/login']);
  }
}
