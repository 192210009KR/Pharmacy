import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CartService } from '../../services/cart';
import { OrderService } from '../../services/order';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './cart.html',
  styleUrl: './cart.css'
})
export class CartComponent implements OnInit {
  cartItems: any[] = [];
  userId = 1;
  message = '';

  constructor(
    private cartService: CartService,
    private orderService: OrderService
  ) {}

  ngOnInit(): void {
    this.loadCart();
  }

  loadCart(): void {
    this.cartService.getCart(this.userId).subscribe({
      next: (res: any[]) => {
        this.cartItems = res;
      },
      error: (err: any) => {
        console.error(err);
      }
    });
  }

  removeItem(id: number): void {
    this.cartService.deleteCartItem(id).subscribe({
      next: (res: string) => {
        this.message = res;
        this.loadCart();
      },
      error: (err: any) => {
        console.error(err);
      }
    });
  }

  checkout(): void {
    this.orderService.createOrder({ userId: this.userId }).subscribe({
      next: (res: string) => {
        this.message = res;
        this.loadCart();
      },
      error: (err: any) => {
        console.error(err);
      }
    });
  }

  getTotal(): number {
    return this.cartItems.reduce((sum: number, item: any) => {
      return sum + (item.medicine?.price || 0) * item.quantity;
    }, 0);
  }
}