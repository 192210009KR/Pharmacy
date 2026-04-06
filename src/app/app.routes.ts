import { Routes } from '@angular/router';
import { CartComponent } from './components/cart/cart';
import { OrdersComponent } from './components/orders/orders';

export const routes: Routes = [
  { path: '', redirectTo: 'cart', pathMatch: 'full' },
  { path: 'cart', component: CartComponent },
  { path: 'orders', component: OrdersComponent }
];