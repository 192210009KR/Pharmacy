import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class CartService {
  private api = 'http://localhost:5285/api/Cart';

  constructor(private http: HttpClient) {}

  addToCart(data: { userId: number; medicineId: number; quantity: number }): Observable<string> {
    return this.http.post(this.api + '/add', data, { responseType: 'text' });
  }

  getCart(userId: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.api}/${userId}`);
  }

  deleteCartItem(id: number): Observable<string> {
    return this.http.delete(`${this.api}/${id}`, { responseType: 'text' });
  }
}