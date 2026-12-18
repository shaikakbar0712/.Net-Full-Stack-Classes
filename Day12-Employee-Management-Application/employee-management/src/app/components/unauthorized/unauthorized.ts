import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  imports: [RouterLink],
  selector: 'app-unauthorized',
  standalone: true,
  templateUrl: './unauthorized.html',
})
export class Unauthorized {}
