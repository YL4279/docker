import { Component, inject, DestroyRef } from '@angular/core';
import { CommonModule } from '@angular/common'; // הוספתי ליתר ביטחון
import { FormsModule } from '@angular/forms'; // <--- חובה להוסיף את זה!
import { CartService } from '../../../../Services/cart/cart-service';
import {  CartItem, UpdateCartItem } from '../../../../Models/cart.model';
import { RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';


//PrimeNG Imports
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { InputNumberModule } from 'primeng/inputnumber';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';

@Component({
  selector: 'app-cart',
  imports: [CommonModule, FormsModule, TableModule, ButtonModule, InputNumberModule, ToastModule, RouterLink],
  providers: [MessageService],
  templateUrl: './cart.html',
  styleUrl: './cart.scss',
})
export class Cart {
  cartSrvc: CartService = inject(CartService);
  messageService: MessageService = inject(MessageService);
  private destroyRef = inject(DestroyRef);
  
  // Use signals from service directly
  cartItems = this.cartSrvc.cartItems;
  
  ngOnInit() {
    this.refreshCart();
  }

  refreshCart() {
    this.cartSrvc.getCartItems()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {}, // Signal auto-updates
        error: (err) => {
          console.error('Error fetching cart items:', err);
          this.messageService.add({
            severity: 'error',
            summary: 'שגיאה',
            detail: 'שגיאה בטעינת העגלה'
          });
        }
      });
  }

  

  updatateCartItem(item: UpdateCartItem) {
    this.cartSrvc.updateCartItem(item)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          // Cart auto-refreshes via service
          this.messageService.add({
            severity: 'success',
            summary: 'הצלחה',
            detail: 'פריט העדכון בעגלה בוצע בהצלחה'
          });
        },
        error: (err) => {
          console.error('Error updating cart item:', err);

          const serverMsg = err.error?.message || err.message || 'אירעה שגיאה בעדכון';

          this.messageService.add({
            severity: 'error',
            summary: 'שגיאה',
            detail: serverMsg
          });
        }
      });
  }

  removeCartItem(itemId: number) {
    this.cartSrvc.removeCartItem(itemId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          // Cart auto-refreshes via service
          this.messageService.add({ severity: 'success', summary: 'הצלחה', detail: 'הפריט הוסר מהעגלה' });
        },
        error: (err) => {
          console.error('Error removing cart item:', err);
          const serverMsg = err.error?.message || err.message || 'אירעה שגיאה בהסרה';
          this.messageService.add({ severity: 'error', summary: 'שגיאה', detail: serverMsg });
        }
      });
  }

  
}
