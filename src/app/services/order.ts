import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class OrderService {
  private api = 'http://localhost:5285/api/Orders';

  constructor(private http: HttpClient) {}

  createOrder(data: { userId: number }): Observable<string> {
    return this.http.post(this.api, data, { responseType: 'text' });
  }

  getOrders(userId: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.api}/${userId}`);
  }
}