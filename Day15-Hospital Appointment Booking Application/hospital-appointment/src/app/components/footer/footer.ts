import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  imports: [RouterLink],
  selector: 'app-footer',
  standalone: true,
  templateUrl: './footer.html',
  styleUrl: './footer.css',
})
export class Footer {
  hospitalName = 'CityCare Hospital';

  email = 'contact@citycare.example';

  phone = '+91 00000 00000';

  address = 'India';

  currentYear = new Date().getFullYear();
}
