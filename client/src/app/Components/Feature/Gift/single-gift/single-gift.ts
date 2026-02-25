import { Component, inject, DestroyRef, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { GiftService } from '../../../../Services/gift/gift-service';
import { giftModel } from '../../../../Models/gift.model';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { CommonModule } from '@angular/common';
import { CardModule } from 'primeng/card';
import { ButtonModule } from 'primeng/button';
import { TagModule } from 'primeng/tag';
import { ProgressSpinnerModule } from 'primeng/progressspinner';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';
import { CartService } from '../../../../Services/cart/cart-service';
import { AddToCart } from '../../../../Models/cart.model';
import { AuthService } from '../../../../Services/auth/authService';

@Component({
  selector: 'app-single-gift',
  imports: [CommonModule, CardModule, ButtonModule, TagModule, ProgressSpinnerModule, ToastModule],
  providers: [MessageService],
  templateUrl: './single-gift.html',
  styleUrl: './single-gift.scss',
})
export class SingleGift {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private giftSrv = inject(GiftService);
  private cartSrvc = inject(CartService);
  private authSrv = inject(AuthService);
  private messageService = inject(MessageService);
  private destroyRef = inject(DestroyRef);

  gift = signal<giftModel | null>(null);
  loading = signal<boolean>(true);
  error = signal<string | null>(null);

  ngOnInit() {
    const id = this.route.snapshot.paramMap.get('id');
    
    if (!id) {
      this.error.set('מזהה מתנה לא תקין');
      this.loading.set(false);
      return;
    }

    this.loadGift(+id);
  }

  loadGift(id: number) {
    this.loading.set(true);
    this.error.set(null);

    this.giftSrv.getGiftById(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (data) => {
          this.gift.set(data);
          this.loading.set(false);
        },
        error: (err) => {
          console.error('Failed to load gift:', err);
          this.error.set('שגיאה בטעינת המתנה');
          this.loading.set(false);
        }
      });
  }

  goBack() {
    this.router.navigate(['/allGift']);
  }

  isRaffleed(): boolean {
    return this.gift()?.winnerName != null;
  }

  addToCart() {
    const currentGift = this.gift();
    if (!currentGift) return;

    const item: AddToCart = {
      giftId: currentGift.id,
      quantity: 1
    };

    this.cartSrvc.addToCart(item)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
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
