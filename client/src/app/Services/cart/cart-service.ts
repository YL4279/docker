import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { tap, switchMap, map } from 'rxjs/operators';
import { AddToCart, CartItem, UpdateCartItem } from '../../Models/cart.model';

@Injectable({
  providedIn: 'root',
})
export class CartService {
  http: HttpClient = inject(HttpClient);
  BASE_URL ='https://localhost:7263/api/cart';
  

  cartItems = signal<CartItem[]>([]);

  cartCount = computed(() =>
    this.cartItems().reduce((sum, item) => sum + item.quantity, 0)
  );

  totalCartPrice = computed(() => 
    this.cartItems().reduce((sum, item) => sum + item.totalPrice, 0)
  );

  getCartItems(): Observable<CartItem[]> {
    return this.http.get<CartItem[]>(this.BASE_URL).pipe(
      tap({
        next: (items) => this.cartItems.set(items),
        error: () => this.cartItems.set([])
      })
    );
  }

  addToCart(item: AddToCart): Observable<void> {
    return this.http.post<void>(`${this.BASE_URL}/add`, item).pipe(
      switchMap(() => this.getCartItems()),
      map(() => undefined) // Convert CartItem[] to void
    );
  }

  updateCartItem(item: UpdateCartItem): Observable<void> {
    return this.http.put<void>(`${this.BASE_URL}/update`, { itemId: item.giftId, quantity: item.quantity }).pipe(
      switchMap(() => this.getCartItems()),
      map(() => undefined) // Convert CartItem[] to void
    );
  }

  removeCartItem(itemId: number): Observable<void> {
    return this.http.delete<void>(`${this.BASE_URL}/${itemId}`).pipe(
      switchMap(() => this.getCartItems()),
      map(() => undefined) // Convert CartItem[] to void
    );
  }

  checkout(): Observable<void> {
    return this.http.post<void>(`${this.BASE_URL}/checkout`, {}).pipe(
      tap({
        next: () => this.cartItems.set([]),
        error: () => {}
      })
    );
  }
}
