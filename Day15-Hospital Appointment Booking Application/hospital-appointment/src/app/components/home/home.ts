import { Component } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  imports: [],
  selector: 'app-home',
  standalone: true,
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home {
  hospitalName = 'CityCare Hospital';

  description =
    'Providing quality healthcare with experienced doctors, modern medical facilities and compassionate patient care.';

  hospitalImageUrl = 'https://images.unsplash.com/photo-1586773860418-d37222d8fce3?w=1000';

  constructor(private router: Router) {}

  bookAppointment(): void {
    this.router.navigate(['/appointments']);
  }
}
