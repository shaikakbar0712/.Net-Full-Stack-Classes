import { Component, signal } from '@angular/core';
// import { RouterOutlet } from '@angular/router';
// import { Count } from './count/count';
// import { Login } from './login/login';
// import { Register } from './register/register';
// import { Login } from './pages/login/login';
// import { Register } from './pages/register/register';
// import { Dashboard } from './pages/dashboard/dashboard';
// import { About } from './pages/about/about';
// import { Cart } from './pages/cart/cart';
// import { Contact } from './pages/contact/contact';
// import { Products } from './pages/products/products';
import { RouterLink, RouterOutlet } from '@angular/router';
@Component({
  imports: [RouterLink, RouterOutlet],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('ecommerce');
}
