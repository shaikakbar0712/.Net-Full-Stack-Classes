import { Component, signal } from '@angular/core';
// import { RouterOutlet } from '@angular/router';
import { Count } from './count/count';
import { Login } from './login/login';
import { Register } from './register/register';

@Component({
  imports: [Count,Login,Register],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('ecommerce');
}
