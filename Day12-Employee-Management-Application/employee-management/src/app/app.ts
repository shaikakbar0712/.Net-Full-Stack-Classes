
import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';

import { Header } from './pages/header/header';
import { Footer } from './pages/footer/footer';

@Component({
  imports: [RouterOutlet, Header, Footer],
  selector: 'app-root',
  standalone: true,
  templateUrl: './app.html'
})
export class App {}
