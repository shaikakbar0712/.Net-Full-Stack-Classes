import { Component, inject } from '@angular/core';
import { Router, RouterLink, RouterOutlet } from '@angular/router';

@Component({
  imports: [RouterLink, RouterOutlet],
  selector: 'app-profile',
  styleUrl: './profile.css',
  templateUrl: './profile.html',
})
export class Profile {
  route = inject(Router);
  logout() {
    localStorage.removeItem('token');
    localStorage.removeItem('role');
    this.route.navigate(['/login']);
  }
}
