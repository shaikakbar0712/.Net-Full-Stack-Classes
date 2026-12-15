import { Routes } from '@angular/router';
import { Register } from './pages/register/register';
import { Login } from './pages/login/login';
import { About } from './pages/about/about';
import { Contact } from './pages/contact/contact';
import { Products } from './pages/products/products';
import { Cart } from './pages/cart/cart';
import { Dashboard } from './pages/dashboard/dashboard';

export const routes: Routes = [
  {path:"" , component:Register},
  {path:"login", component:Login},
  {path:"about", component:About},
  {path:"contact", component:Contact},
  {path:"product/:id", component:Products},
  {path:"cart", component:Cart},
  {path:"dashboard", component:Dashboard},
];
