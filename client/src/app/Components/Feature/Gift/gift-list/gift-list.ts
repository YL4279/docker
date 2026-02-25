import { Component, inject, DestroyRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { GiftService } from '../../../../Services/gift/gift-service';
import { GiftFilter, giftModel } from '../../../../Models/gift.model';
import { CommonModule } from '@angular/common';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';


// PrimeNG Modules
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';
import { CardModule } from 'primeng/card';
import { ButtonModule } from 'primeng/button';
import { TagModule } from 'primeng/tag';
import { InputTextModule } from 'primeng/inputtext';
import { InputNumberModule } from 'primeng/inputnumber';
import { CartService } from '../../../../Services/cart/cart-service';
import { AddToCart } from '../../../../Models/cart.model';
import { AuthService } from '../../../../Services/auth/authService';


@Component({
  selector: 'app-gift-list',
  imports: [FormsModule, CommonModule, CardModule, ButtonModule, TagModule, InputTextModule, InputNumberModule, ToastModule],
  providers: [MessageService],
  templateUrl: './gift-list.html',
  styleUrl: './gift-list.scss',
})
export class GiftList {
  giftSrv: GiftService = inject(GiftService)
  cartSrvc: CartService = inject(CartService);
  authSrv: AuthService = inject(AuthService);
  messageService: MessageService = inject(MessageService);
  router: Router = inject(Router);
  private destroyRef = inject(DestroyRef);
  
  raffleed: boolean = false;

  gifts: giftModel[] = [];

  myFilter: GiftFilter = {
    category: '',
    ticketPrice: 0
  }

  ngOnInit() {
    this.getAll()
  }

  isRaffleed(gift: giftModel): boolean {
    return gift.winnerName != null;
  }

  getAll() {
    this.giftSrv.getAll(this.myFilter)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (data) => {
          this.gifts = data;
        },
        error: (err) => console.error('Error loading gifts:', err)
      });
  }


  clearFilter() {
    this.myFilter = { category: '', ticketPrice: 0 };
    this.getAll(); // רענון הרשימה
  }

  viewGift(giftId: number) {
    this.router.navigate(['/gift', giftId]);
  }


  addToCart(item: AddToCart) {
    this.cartSrvc.addToCart(item)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          // Cart auto-refreshes via service
          this.messageService.add({
            severity: 'success',
            summary: 'הצלחה',
            detail: 'הפריט נוסף לעגלה בהצלחה'
          });
        },
        error: (err) => {
          console.error('Error adding to cart:', err);

          const serverMsg = err.error?.message || err.message || 'אירעה שגיאה בהוספה';

          this.messageService.add({
            severity: 'error',
            summary: 'שגיאה',
            detail: serverMsg
          });
        }
      });
  }

  



}
